var saat_isteği_no = 0;

function bugün_metni() {
    var bugün = new Date();
    var ay = ("0" + (bugün.getMonth() + 1)).slice(-2);
    var gün = ("0" + bugün.getDate()).slice(-2);
    return bugün.getFullYear() + "-" + ay + "-" + gün;
}

function saat_mesajı_yaz(mesaj) {
    var liste = $("#saat_listesi");
    liste.empty();
    liste.append($("<div>").addClass("text-muted small").text(mesaj));
}

function seçili_saati_işaretle() {
    var saat = $("#saat_kutusu").val();
    var veteriner = $("#veteriner_secimi").val();

    $("#saat_listesi .saat-dugmesi").each(function () {
        var düğme = $(this);
        var aynı_mı = düğme.data("saat") === saat && String(düğme.data("veteriner")) === String(veteriner);
        düğme.toggleClass("active", aynı_mı);
    });
}

function veterinerleri_getir() {
    var hizmet_id = $("#hizmet_secimi").val();
    var seçim = $("#veteriner_secimi");
    var önceki = seçim.val();

    var adres = "/api/veterinerler";
    var parametreler = {};
    if (hizmet_id) {
        parametreler.hizmet_id = hizmet_id;
    }

    return $.getJSON(adres, parametreler).done(function (veterinerler) {
        seçim.empty();
        seçim.append($("<option>").val("").text("Veteriner seçiniz"));

        $.each(veterinerler, function (i, veteriner) {
            var seçenek = $("<option>").val(veteriner.id).text(veteriner.tam_ad);
            if (String(veteriner.id) === String(önceki)) {
                seçenek.prop("selected", true);
            }
            seçim.append(seçenek);
        });
    });
}

function saatleri_getir() {
    var liste = $("#saat_listesi");
    if (liste.length === 0) {
        return;
    }

    var hizmet_id = $("#hizmet_secimi").val();
    var tarih = $("#tarih_secimi").val();
    var veteriner_id = $("#veteriner_secimi").val();

    if (!hizmet_id || !tarih) {
        saat_mesajı_yaz("Uygun saatleri görmek için hizmet ve tarih seçiniz.");
        return;
    }

    var parametreler = { hizmet_id: hizmet_id, tarih: tarih };
    if (veteriner_id) {
        parametreler.veteriner_id = veteriner_id;
    }

    var randevu_id = liste.data("randevu");
    if (randevu_id) {
        parametreler.randevu_id = randevu_id;
    }

    saat_isteği_no++;
    var bu_istek = saat_isteği_no;
    saat_mesajı_yaz("Saatler yükleniyor...");

    $.getJSON("/api/veterinerler/uygun", parametreler)
        .done(function (veri) {
            if (bu_istek !== saat_isteği_no) {
                return;
            }

            liste.empty();
            let düğme_sayısı = 0;

            $.each(veri.veterinerler || [], function (i, satır) {
                $.each(satır.saatler || [], function (j, saat) {
                    var düğme = $("<button>")
                        .attr("type", "button")
                        .addClass("btn btn-outline-secondary btn-sm saat-dugmesi")
                        .attr("data-saat", saat)
                        .attr("data-veteriner", satır.veteriner_id);
                    düğme.append($("<strong>").text(saat));
                    düğme.append(" ");
                    düğme.append($("<small>").text(satır.veteriner));
                    liste.append(düğme);
                    düğme_sayısı++;
                });
            });

            if (düğme_sayısı == 0) {
                saat_mesajı_yaz("Bu tarihte uygun saat bulunamadı.");
                return;
            }

            seçili_saati_işaretle();
        })
        .fail(function () {
            if (bu_istek === saat_isteği_no) {
                saat_mesajı_yaz("Uygun saatler alınamadı, lütfen tekrar deneyiniz.");
            }
        });
}

function fotoğraf_önizle(dosya_kutusu) {
    var önizleme = $("#fotograf_onizleme");
    if (önizleme.length === 0 || !dosya_kutusu.files || dosya_kutusu.files.length === 0) {
        return;
    }

    var dosya = dosya_kutusu.files[0];
    if (!dosya.type || dosya.type.indexOf("image/") !== 0) {
        return;
    }

    let okuyucu = new FileReader();
    okuyucu.onload = function (olay) {
        önizleme.attr("src", olay.target.result).removeClass("d-none");
    };
    okuyucu.readAsDataURL(dosya);
}

function anahtarı_kopyala() {
    var kutu = $("#yeni_anahtar");
    var düğme = $("#anahtar_kopyala");
    var anahtar = kutu.val();

    function bitti() {
        düğme.html('<i class="bi bi-check2"></i> Kopyalandı');
    }

    if (navigator.clipboard && window.isSecureContext) {
        navigator.clipboard.writeText(anahtar).then(bitti);
    } else {
        kutu.trigger("select");
        document.execCommand("copy");
        bitti();
    }
}

$(document).ready(function () {
    $(document).on("submit", ".silme-formu", function () {
        var mesaj = $(this).data("mesaj") || "Bu kaydı silmek istediğinize emin misiniz?";
        return confirm(mesaj);
    });

    var tarih_kutusu = $("#tarih_secimi");
    if (tarih_kutusu.length > 0 && !tarih_kutusu.attr("min")) {
        tarih_kutusu.attr("min", bugün_metni());
    }

    $("#hizmet_secimi").on("change", function () {
        $("#saat_kutusu").val("");
        veterinerleri_getir().always(saatleri_getir);
    });

    $("#veteriner_secimi").change(function () {
        saatleri_getir();
    });

    tarih_kutusu.on("change", function () {
        saatleri_getir();
    });

    $("#saat_kutusu").on("change", function () {
        seçili_saati_işaretle();
    });

    $("#saat_listesi").on("click", ".saat-dugmesi", function () {
        var düğme = $(this);
        $("#saat_kutusu").val(düğme.data("saat")).trigger("blur");
        $("#veteriner_secimi").val(String(düğme.data("veteriner")));
        $("#saat_listesi .saat-dugmesi").removeClass("active");
        düğme.addClass("active");
    });

    if ($("#saat_listesi").length > 0) {
        saatleri_getir();
    }

    $("#fotograf_secimi").on("change", function () {
        fotoğraf_önizle(this);
    });

    $(".ondalik").on("input", function () {
        var yazi = $(this).val();
        if (yazi.indexOf(",") != -1) {
            $(this).val(yazi.replace(",", "."));
        }
    });

    $("#anahtar_kopyala").on("click", function () {
        anahtarı_kopyala();
    });
});

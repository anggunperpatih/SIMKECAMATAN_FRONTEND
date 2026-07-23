// ==== Toggle sidebar (mobile) ====
document.addEventListener("DOMContentLoaded", function () {
    var burger = document.getElementById("burgerBtn");
    var sidebar = document.getElementById("sidebar");
    if (burger && sidebar) {
        burger.addEventListener("click", function () {
            sidebar.classList.toggle("open");
        });
    }

    initRealtimeNotifikasi();
});

// ==== Koneksi SignalR ke Hub Notifikasi Backend ====
// Menampilkan status koneksi (dot hijau berdenyut) dan notifikasi toast sederhana.
function initRealtimeNotifikasi() {
    var dot = document.getElementById("realtimeDot");
    var hubUrl = (window.API_BASE_URL || "https://localhost:5001/") + "hubs/notifikasi";

    try {
        var connection = new signalR.HubConnectionBuilder()
            .withUrl(hubUrl)
            .withAutomaticReconnect()
            .build();

        connection.on("MenerimaNotifikasi", function (pesan) {
            tampilkanToast(pesan);
        });

        connection.start()
            .then(function () {
                if (dot) dot.classList.add("live");
                connection.invoke("MasukGrup", "InternalGroup").catch(function () {});
            })
            .catch(function () {
                if (dot) dot.classList.remove("live");
            });
    } catch (e) {
        // SignalR client tidak wajib aktif agar halaman tetap berfungsi normal
        console.warn("SignalR tidak dapat diinisialisasi:", e);
    }
}

function tampilkanToast(pesan) {
    var el = document.createElement("div");
    el.textContent = pesan;
    el.style.position = "fixed";
    el.style.bottom = "20px";
    el.style.right = "20px";
    el.style.background = "#10233d";
    el.style.color = "#fff";
    el.style.padding = "12px 18px";
    el.style.borderRadius = "12px";
    el.style.boxShadow = "0 10px 30px rgba(0,0,0,.2)";
    el.style.fontSize = "13.5px";
    el.style.zIndex = "9999";
    el.style.maxWidth = "320px";
    document.body.appendChild(el);
    setTimeout(function () { el.remove(); }, 6000);
}

// ==== Konfirmasi hapus data ====
function konfirmasiHapus(formEl, pesan) {
    if (confirm(pesan || "Yakin ingin menghapus data ini?")) {
        formEl.submit();
    }
    return false;
}

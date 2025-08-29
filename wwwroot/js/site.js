// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
(function () {
    // theme swap, keeps your palette values but flips intensity
    window.toggleTheme = function () {
        const body = document.body;
        body.classList.toggle('theme-alt');
    };

    // simple toast if TempData has a message
    document.addEventListener('DOMContentLoaded', function () {
        const toastMsg = document.getElementById('toastMsg');
        if (toastMsg && toastMsg.textContent.trim().length > 0) {
            const toastEl = document.getElementById('toastInfo');
            const toast = new bootstrap.Toast(toastEl, { delay: 2000 });
            toast.show();
        }
    });
})();

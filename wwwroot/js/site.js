// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

// Highlight the current page in the navbar (styled by .nav-link.active in polish.css)
document.addEventListener("DOMContentLoaded", function () {
    var section = window.location.pathname.split("/")[1].toLowerCase() || "home";
    document.querySelectorAll(".navbar .nav-link").forEach(function (link) {
        var linkSection = (link.getAttribute("href") || "/").split("/")[1].toLowerCase() || "home";
        if (linkSection === section) {
            link.classList.add("active");
            link.setAttribute("aria-current", "page");
        }
    });
});

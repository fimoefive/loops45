// Please see documentation at https://docs.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
document.addEventListener("DOMContentLoaded", function () {
    const dropdownToggles = document.querySelectorAll(".dropdown > .dropdown-toggle");

    dropdownToggles.forEach(function (toggle) {
        toggle.addEventListener("click", function (e) {
            if (window.innerWidth <= 768) {
                e.preventDefault(); // Prevent navigating away on first tap
                e.stopPropagation();

                const parentLi = this.parentElement;

                // Close sibling dropdowns at the same level
                const siblings = parentLi.parentElement.querySelectorAll(":scope > .dropdown.open");
                siblings.forEach(function (sibling) {
                    if (sibling !== parentLi) {
                        sibling.classList.remove("open");
                    }
                });

                parentLi.classList.toggle("open");
            }
        });
    });
});

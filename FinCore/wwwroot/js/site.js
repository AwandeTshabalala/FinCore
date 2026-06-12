// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

document.addEventListener("DOMContentLoaded", function () {
    initializeAlerts();
});

function initializeAlerts() {
    const alertData = document.getElementById("alert-data");
    if (!alertData) {
        return;
    }

    const errorMessage = alertData.dataset.error;
    const successMessage = alertData.dataset.success;

    if (errorMessage) {
        Swal.fire({
            icon: "error",
            title: "Error...",
            iconColor: "#Ff0000",
            text: errorMessage,
            timer: 3000
        });
    }
    else if (successMessage) {
        Swal.fire({
            icon: "success",
            title: "Success",
            iconColor: "#05ff05",
            text: successMessage,
            confirmButtonColor: "#28a745",
            timer: 3000
        });
    }
}
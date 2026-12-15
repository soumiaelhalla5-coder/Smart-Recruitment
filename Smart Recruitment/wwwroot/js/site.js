document.addEventListener("DOMContentLoaded", function () {

    // Confirmation before deleting
    const deleteForms = document.querySelectorAll(".delete-form");

    deleteForms.forEach(function (form) {
        form.addEventListener("submit", function (event) {
            const confirmed = confirm(
                "Voulez-vous vraiment supprimer cet élément ?"
            );

            if (!confirmed) {
                event.preventDefault();
            }
        });
    });

    // Automatic dismissal of alerts
    const alerts = document.querySelectorAll(".alert");

    alerts.forEach(function (alert) {
        setTimeout(function () {
            if (typeof bootstrap !== "undefined") {
                bootstrap.Alert.getOrCreateInstance(alert).close();
            }
        }, 5000);
    });

});
// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

document.addEventListener("DOMContentLoaded", function () {
    // 1. Success Popup after Create, Edit, or Delete
    const toastElement = document.getElementById("toast-message");
    if (toastElement) {
        const message = toastElement.getAttribute("data-message");
        Swal.fire({
            icon: "success",
            title: "Done!",
            text: message,
            timer: 2200,
            showConfirmButton: false
        });
    }

    // 2. Confirmation Popup before deleting a task
    const deleteForms = document.querySelectorAll(".delete-form");
    deleteForms.forEach(form => {
        form.addEventListener("submit", function (e) {
            e.preventDefault();
            const taskTitle = form.getAttribute("data-title");

            Swal.fire({
                title: "Are you sure?",
                text: `You are about to delete "${taskTitle}". This cannot be undone!`,
                icon: "warning",
                showCancelButton: true,
                confirmButtonColor: "#dc3545",
                cancelButtonColor: "#6c757d",
                confirmButtonText: "Yes, delete it!"
            }).then((result) => {
                if (result.isConfirmed) {
                    form.submit();
                }
            });
        });
    });
});
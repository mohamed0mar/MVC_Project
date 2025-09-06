// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
function confirmDelete(url) {
    Swal.fire({
        title: 'Are you sure?',
        text: "This department will be permanently deleted!",
        icon: 'warning',
        showCancelButton: true,
        confirmButtonColor: '#d33',
        cancelButtonColor: '#3085d6',
        confirmButtonText: 'Yes, delete it!',
        cancelButtonText: 'Cancel'
    }).then((result) => {
        if (result.isConfirmed) {
            // Redirect to delete action
            window.location.href = url;

            // OR: if you want to use AJAX instead of redirect:
            /*
            $.post(url, function () {
                Swal.fire('Deleted!', 'The department has been removed.', 'success')
                    .then(() => location.reload());
            });
            */
        }
    });
}
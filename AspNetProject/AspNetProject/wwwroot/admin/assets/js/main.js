"use strict";

//author delete
let deleteBtns = document.querySelectorAll(".delete-author-btn");

deleteBtns.forEach(btn => {
    btn.addEventListener("click", function(e) {
        e.preventDefault();
        let authorId = parseInt(this.getAttribute("data-id"));

        Swal.fire({
            title: 'Are you sure?',
            text: "You won't be able to revert this!",
            icon: 'warning',
            showCancelButton: true,
            confirmButtonColor: '#d33',
            cancelButtonColor: '#6c757d',
            confirmButtonText: 'Yes, delete it!'
        }).then((result) => {
            if (result.isConfirmed) {
                fetch(`/Admin/Author/Delete/${authorId}`, {
                    method: 'POST',
                    headers: {
                        'Content-Type': 'application/json',
                    }
                })
                .then(response => {
                    if (response.ok) {
                        Swal.fire(
                            'Deleted!',
                            'The author has been deleted.',
                            'success'
                        ).then(() => {
                            btn.parentNode.parentNode.remove();
                        });
                    } else {
                        Swal.fire(
                            'Error!',
                            'Failed to delete the author.',
                            'error'
                        );
                    }
                })
                .catch(error => {
                    console.error('Error:', error);
                    Swal.fire(
                        'Error!',
                        'An error occurred while deleting the author.',
                        'error'
                    );
                });
            }
        });
    })

});

//brand delete
    let deleteBrandBtns = document.querySelectorAll(".delete-brand-btn");

    deleteBrandBtns.forEach(btn => {
        btn.addEventListener("click", function(e) {
            let brandId = parseInt(this.getAttribute("data-id"));

            Swal.fire({
                title: 'Are you sure?',
                text: "You won't be able to revert this!",
                icon: 'warning',
                showCancelButton: true,
                confirmButtonColor: '#d33',
                cancelButtonColor: '#6c757d',
                confirmButtonText: 'Yes, delete it!'
            }).then((result) => {
                if (result.isConfirmed) {
                    fetch(`/Admin/Brand/Delete/${brandId}`, {
                        method: 'POST',
                        headers: {
                            'Content-Type': 'application/json',
                        }
                    })
                        .then(response => {
                            if (response.ok) {
                                Swal.fire(
                                    'Deleted!',
                                    'The brand has been deleted.',
                                    'success'
                                ).then(() => {
                                    btn.parentNode.parentNode.remove();
                                });
                            } else {
                                Swal.fire(
                                    'Error!',
                                    'Failed to delete the author.',
                                    'error'
                                );
                            }
                        })
                        .catch(error => {
                            console.error('Error:', error);
                            Swal.fire(
                                'Error!',
                                'An error occurred while deleting the author.',
                                'error'
                            );
                        });
                }
            });
        })

    });

//user delete
let deleteUserBtns = document.querySelectorAll(".delete-user-btn");

deleteUserBtns.forEach(btn => {
    btn.addEventListener("click", function(e) {
        e.preventDefault();
        let userId = this.getAttribute("data-id");

        Swal.fire({
            title: 'Are you sure?',
            text: "You won't be able to revert this!",
            icon: 'warning',
            showCancelButton: true,
            confirmButtonColor: '#d33',
            cancelButtonColor: '#6c757d',
            confirmButtonText: 'Yes, delete it!'
        }).then((result) => {
            if (result.isConfirmed) {
                fetch(`/Admin/Account/Delete/${userId}`, {
                    method: 'POST',
                    headers: {
                        'Content-Type': 'application/json',
                    }
                })
                .then(response => {
                    if (response.ok) {
                        Swal.fire(
                            'Deleted!',
                            'The user has been deleted.',
                            'success'
                        ).then(() => {
                            btn.parentNode.parentNode.remove();
                        });
                    } else {
                        Swal.fire(
                            'Error!',
                            'Failed to delete the user.',
                            'error'
                        );
                    }
                })
                .catch(error => {
                    console.error('Error:', error);
                    Swal.fire(
                        'Error!',
                        'An error occurred while deleting the user.',
                        'error'
                    );
                });
            }
        });
    })

});
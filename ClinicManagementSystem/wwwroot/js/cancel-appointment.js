function Cancel(url) {
    Swal.fire({
        title: "هل أنت متأكد",
        text: "بمجرد تنفيذ أمر إلغا الموعد، لا يمكنك التراجع عن هذا",
        icon: "warning",
        showCancelButton: true,
        confirmButtonColor: "#3085d6",
        cancelButtonColor: "#d33",
        cancelButtonText: "تراجع",
        confirmButtonText: "نعم، إلغاء"
    }).then((result) => {
        if (result.isConfirmed) {
            $.ajax({
                url: url,
                type: "PUT",
                success: function (data) {
                    if (data.success) {
                        toastr.success(data.message);
                        setTimeout(function () {
                            location.reload();
                        }, 1500);

                    } else {
                        toastr.error(data.message);
                    }
                },
                error: function (data) {
                    toastr.error("حدث خطأ أثناء محاولة الاتصال بالخادم.");
                }
            })
        }
    });
}
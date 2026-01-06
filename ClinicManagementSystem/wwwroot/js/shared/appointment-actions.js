window.appointmentActions = (function () {
    function SoftDelete(url) {
        Swal.fire({
            title: "هل أنت متأكد؟",
            text: "بمجرد حذف الموعد، لا يمكنك التراجع عن هذا الإجراء.",
            input: 'text',
            inputPlaceholder: 'سبب الحذف مطلوب',
            icon: "warning",
            showCancelButton: true,
            confirmButtonColor: "#3085d6",
            cancelButtonColor: "#d33",
            cancelButtonText: "إلغاء",
            confirmButtonText: "نعم، حذف",
            preConfirm: (value) => {
                if (!value) {
                    Swal.showValidationMessage('السبب مطلوب لحذف الموعد');
                }
                return value
            }
        }).then(result => {
            if (result.isConfirmed) {
                $.ajax({
                    url: url,
                    type: "PUT",
                    success: function (data) {
                        safeRefresh();
                        data.success ? toastr.success(data.message) : toastr.error(data.message);
                        window.notifications.refreshUnreadCount();
                        window.notifications.refreshFragment();
                    },
                    error: () => toastr.error("حدث خطأ أثناء الاتصال بالخادم.")
                });
            }
        });
    }

    function Cancel(url, isAdmin = false) {
        Swal.fire({
            title: "هل أنت متأكد؟",
            text: "بمجرد إلغاء الموعد، لا يمكنك التراجع عن هذا الإجراء.",
            input: 'text',
            inputPlaceholder: isAdmin ? 'سبب الإلغاء (مطلوب)' : 'سبب الإلغاء (اختياري)',
            icon: "warning",
            showCancelButton: true,
            confirmButtonColor: "#3085d6",
            cancelButtonColor: "#d33",
            cancelButtonText: "تراجع",
            confirmButtonText: "نعم، إلغاء",
            preConfirm: (value) => {
                if (!value && isAdmin) {
                    Swal.showValidationMessage('السبب مطلوب لالغاء الموعد');
                }
                return value
            }
        }).then(result => {
            if (result.isConfirmed) {
                const reason = result.value;
                const urlWithParams = `${url}?reason=${encodeURIComponent(reason)}`;
                $.ajax({
                    url: urlWithParams,
                    type: "PUT",
                    success: function (data) {
                        safeRefresh();
                        data.success ? toastr.success(data.message) : toastr.error(data.message);
                        window.notifications.refreshUnreadCount();
                        window.notifications.refreshFragment();
                    },
                    error: () => toastr.error("حدث خطأ أثناء الاتصال بالخادم.")
                });
            }
        });
    }

    function HardDelete(url) {
        Swal.fire({
            title: "حذف نهائي",
            text: "سيتم حذف السجل نهائيًا. الرجاء إدخال السبب (مطلوب).",
            input: 'text',
            inputPlaceholder: 'سبب الحذف (مطلوب)',
            showCancelButton: true,
            confirmButtonColor: "#d33",
            cancelButtonColor: "#3085d6",
            cancelButtonText: "إلغاء",
            confirmButtonText: "نعم، حذف نهائي",
            preConfirm: (value) => {
                if (!value) {
                    Swal.showValidationMessage('السبب مطلوب للحذف النهائي');
                }
                return value;
            }
        }).then((result) => {
            if (result.isConfirmed) {
                const reason = result.value;
                const urlWithParams = `${url}?mode=hard&reason=${encodeURIComponent(reason)}`;
                $.ajax({
                    url: urlWithParams,
                    type: "DELETE",
                    success: function (data) {
                        safeRefresh();
                        data.success ? toastr.success(data.message) : toastr.error(data.message);
                    },
                    error: function () {
                        toastr.error("حدث خطأ أثناء محاولة الاتصال بالخادم.");
                    }
                });
            }
        });
    }

    function safeRefresh() {
        // If DataTable exists, reload it
        if (window.dataTable && typeof window.dataTable.ajax !== "undefined") {
            window.dataTable.ajax.reload();
        }
        // Otherwise, refresh the page
        else {
            location.reload();
        }
    }
    return {
        SoftDelete: SoftDelete,
        Cancel: Cancel,
        HardDelete: HardDelete
    };
})(); // <-- INVOKE here

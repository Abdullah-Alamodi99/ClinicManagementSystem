// Control footer 
$(document).ready(function () {
    // === Footer positioning ===
    function checkScroll() {
        const hasVerticalScroll = document.documentElement.scrollHeight > window.innerHeight - 57;

        if (hasVerticalScroll) {
            $('#mainFooter').removeClass('fixed-bottom');
        } else {
            $('#mainFooter').addClass('fixed-bottom');
        }
    }
    checkScroll();
    $(window).on('resize scroll', checkScroll);

    // === Global Spinner ===
    window.Spinner = {
        show: function () {
            const spinner = $("#loadingSpinner");
            spinner.removeClass("d-none").addClass("show");
        },
        hide: function () {
            const spinner = $("#loadingSpinner");
            spinner.removeClass("show");
            // Delay hiding for smooth fade-out
            setTimeout(() => spinner.addClass("d-none"), 300);
        }
    };

    // Auto spinner for all AJAX requests
    $(document).ajaxStart(() => Spinner.show());
    $(document).ajaxStop(() => Spinner.hide());

    // === Global Error Modal Function ===
    window.showGlobalError = function (message) {
        if (!message) message = "حدث خطأ غير متوقع. حاول مرة أخرى لاحقًا.";
        $("#globalErrorMessage").text(message);
        const modal = new bootstrap.Modal(document.getElementById("globalErrorModal"));
        modal.show();
    };

    // === Global AJAX Error Handling ===
    $(document).ajaxError(function (event, jqxhr, settings, thrownError) {
        let message = "حدث خطأ غير متوقع. حاول مرة أخرى لاحقاً.";

        switch (jqxhr.status) {
            case 0:
                message = "تعذر الاتصال بالخادم. تحقق من اتصال الإنترنت.";
                break;
            case 400:
                message = "طلب غير صالح. تأكد من صحة البيانات.";
                break;
            case 401:
                message = "يجب تسجيل الدخول للوصول إلى هذه الصفحة.";
                break;
            case 403:
                message = "ليس لديك صلاحية للوصول إلى هذا المورد.";
                break;
            case 404:
                message = "العنصر المطلوب غير موجود أو تم حذفه.";
                break;
            case 500:
                message = "حدث خطأ داخلي في الخادم.";
                break;
        }

        showGlobalError(message);
    });

    // set main right padding based on sidebar presence
    $(function () {
        const sidebar = $('.sidebar, .fixed-sidebar, #sidebarMenu');

        if (sidebar.length === 0) {
            $('body').addClass('no-sidebar');
        } else {
            $('body').removeClass('no-sidebar');
        }
    });

    // === Toastr Configuration ===
    toastr.options = {
        closeButton: true,
        progressBar: true,
        positionClass: "toast-top-center",
        rtl: true
    };
});

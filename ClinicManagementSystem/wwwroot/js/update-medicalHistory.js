$(document).ready(function () {

    $('#editMedicalHistoryForm').on('submit', function (e) {
        e.preventDefault();

        var formData = $(this).serialize();

        $.ajax({
            url: '/DoctorArea/Patient/UpdateMedicalHistory',
            type: 'POST',
            data: formData,
            headers: {
                "RequestVerificationToken": $('input[name="__RequestVerificationToken"]').val()
            },
            success: function (response) {
                if (response.success) {
                    $('#editMedicalHistoryModal').modal('hide');
                    toastr.success(response.message);
                    $('#patientMedicalHistoryText').text(response.medicalHistory);
                }
                else {
                    toastr.error(response.message);
                }
            },
            error: function () {
                toastr.error("حدث خطأ في الخادم.");
            }
        });
    });
});
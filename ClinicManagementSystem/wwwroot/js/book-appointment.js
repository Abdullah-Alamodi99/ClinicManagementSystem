$(document).ready(function () {
    const initialTotalDoctorCount = $("#doctorsTotalCount").data('doctors-count');

    if (initialTotalDoctorCount > 6) {
        $("#load-more-btn").show();
    } else {
        $("#load-more-btn").hide();
    }
    function loadDoctors(skip, specialization, append) {
        $.ajax({
            url: "/SharedDoctor/LoadDoctors",
            type: "GET",
            data: { specialization: specialization, skip: skip },
            success: function (result) {
                if (!append) {
                    $("#searchedDoctorsContainer").html(result);
                }
                else {
                    $("#searchedDoctorsContainer").append(result);
                }
                $('#load-more-btn').data('skip', skip + 6);
                $('#load-more-btn').data('spec', specialization);

                const totalDoctorCount = $("#doctorsTotalCount").data('doctors-count');
                const hasMore = totalDoctorCount > skip + 6;

                if (hasMore) {
                    $("#load-more-btn").show();
                } else {
                    $("#load-more-btn").hide();
                }
            }
        });
    }

    $('#specializationDropdown').change(function () {
        const spec = $(this).val();
        loadDoctors(0, spec, false); // filter: reset skip
    });

    $("#load-more-btn").click(function () {
        const skip = $(this).data('skip');
        const spec = $(this).data('spec');
        loadDoctors(skip, spec, true);
    })

    $("#pills-selectDoctorTab").click(function () {
        $("#specializationDropdown").attr('disabled', false);
    });

    // Handle doctor selection and preview

    $(document).on('click', '.selectDoctorBtn', function () {
        var doctorId = $(this).data("doctorid");
        var doctorName = $(this).data("doctorname");
        var specialization = $(this).data("specialization");
        var experience = $(this).data("experience");
        var imageUrl = $(this).data("imageurl");
        var about = $(this).data("about");
        var address = $(this).data("address");
        var gender = $(this).data("gender");

        // set the doctor id for the appointment
        $("#selectedDoctorId").val(doctorId);
        $('#selectedDoctorName').text(doctorName);
        $('#selectedDoctorSpecialization').text(specialization);
        $('#selectedDoctorExperience').text(experience + 'سنوات خبرة');
        $('#selectedDoctorAddress').text(address);
        $('#selectedDoctorAbout').text(about);
        
        $('#specializationDropdown').attr('disabled', true);

        if (!imageUrl) {
            if (gender === 'm') {
                $('#selectedDoctorImage').attr('src', '/images/person-placeholder/Male.webp');
            } else {
                $('#selectedDoctorImage').attr('src', '/images/person-placeholder/FeMale.webp');
            }
        } else {
            $('#selectedDoctorImage').attr('src', `/images/doctors/${imageUrl}`);
        }

        $('#selectedDoctorCard').removeClass('d-none');

        ResetDateTimeAndSlots();
        AppointmentUtils.loadAvailability(doctorId);

        $("#pills-appointmentTab").tab("show");
        
    });

    function ResetDateTimeAndSlots() {
        $("#appointmentDate").val('');
        $("#timeSlotsContainer").addClass("d-none");
        $("#bookAppointment").addClass("d-none");
    }
});
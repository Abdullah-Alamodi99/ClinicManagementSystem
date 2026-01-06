$(document).ready(function () {
    const initialTotalDoctorCount = $("#doctorsTotalCount").data('doctors-count');

    if (initialTotalDoctorCount > 6) {
        $("#load-more-btn").show();
    } else {
        $("#load-more-btn").hide();
    }
    function loadDoctors(skip) {
        $.ajax({
            url: "/SharedDoctor/LoadDoctors",
            type: "GET",
            data: { specialization: null, skip: skip },
            success: function (result) {

                $("#searchedDoctorsContainer").append(result);
                $('#load-more-btn').data('skip', skip + 6);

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

    $("#load-more-btn").click(function () {
        const skip = $(this).data('skip');
        const spec = $(this).data('spec');
        loadDoctors(skip, spec, true);
    })
})
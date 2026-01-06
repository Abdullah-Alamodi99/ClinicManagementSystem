
window.AppointmentUtils = (function () {

    let availableDatesTimes = {};

    function convertTo12HourFormat(time) {
        const [hourStr, minute] = time.split(':');
        let hour = parseInt(hourStr);
        const meridiem = hour >= 12 ? 'م' : 'ص';
        if (hour > 12) hour -= 12;
        if (hour === 0) hour = 12;
        return `${hour.toString().padStart(2, '0')}:${minute} ${meridiem}`;
    }

    function loadAvailability(doctorId, forRescheduling = false) {
        $.get(`/SharedAppointment/GetDoctorFreeSlots?doctorId=${doctorId}`, function (data) {
            availableDatesTimes = data;

            $('#appointmentDate').datepicker('destroy').datepicker({
                format: 'yyyy-mm-dd',
                language: 'ar',
                autoclose: true,
                todayHighlight: true,
                startDate: new Date(),
                beforeShowDay: function (date) {
                    const y = date.getFullYear();
                    const m = String(date.getMonth() + 1).padStart(2, '0');
                    const d = String(date.getDate()).padStart(2, '0');
                    const dateStr = `${y}-${m}-${d}`;
                    return availableDatesTimes[dateStr] ? { enabled: true } : { enabled: false };
                }
            }).on('changeDate', function (e) {
                $("#bookAppointment").addClass("d-none");
                const selectedDate = e.format('yyyy-mm-dd');
                displayTimeSlots(selectedDate);
            });

            if (forRescheduling) {
                const selectedDateTime = $("#appointmentDateTime").val();
                if (selectedDateTime) {
                    const selectedDate = new Date(selectedDateTime);
                    const formattedDate = [
                        selectedDate.getFullYear(),
                        String(selectedDate.getMonth() + 1).padStart(2, '0'),
                        String(selectedDate.getDate()).padStart(2, '0')
                    ].join('-');
                    displayTimeSlots(formattedDate);
                }
            }
        });

        
    }

    function displayTimeSlots(date) {
        const times = availableDatesTimes[date];
        const $container = $("#timeSlots");
        $container.empty();

        if (!times || times.length === 0) {
            $container.html('<div class="alert alert-warning mt-3">لا توجد أوقات متاحة لهذا التاريخ.</div>');
            $("#timeSlotsContainer").removeClass("d-none");
            $("#reschuleReason").addClass("d-none");
            return;
        }

        times.forEach(time => {
            const time12 = convertTo12HourFormat(time);
            const btn = $(`<button type="button" class="btn btn-outline-primary btn-sm m-1 flex-grow-1" style="flex-basis: 25%;">${time12}</button>`);
            btn.on('click', function () {
                const fullDateTime = `${date}T${time}`;
                $("#appointmentDateTime").val(fullDateTime); // Hidden input for DB
                $("#appointmentDate").val(`${date} ${time12}`); // Displayed to user

                $("#bookAppointment").removeClass("d-none");
                $("#reschuleReason").removeClass("d-none");
                $container.find('button').removeClass('active');
                $(this).addClass('active');
            });
            $container.append(btn);
        });

        $("#timeSlotsContainer").removeClass("d-none");
    }

    // Expose public functions
    return {
        loadAvailability: loadAvailability,
        displayTimeSlots: displayTimeSlots,
        convertTo12HourFormat: convertTo12HourFormat
    };

})();
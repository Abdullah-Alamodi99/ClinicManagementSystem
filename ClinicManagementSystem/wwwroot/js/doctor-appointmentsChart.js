
$(document).ready(function () {
    $.ajax({
        url: '/DoctorArea/Dashboard/GetAppointmentsChartData',
        method: 'GET',
        success: function (data) {
            var ctx = document.getElementById('appointmentsChart').getContext('2d');

            new Chart(ctx, {
                type: 'bar',
                data: {
                    labels: data.days,
                    datasets: [{
                        label: 'عدد المواعيد',
                        data: data.counts,
                        backgroundColor: 'rgba(75, 192, 192, 0.6)',
                        borderColor: 'rgba(75, 192, 192, 1)',
                        borderWidth: 1
                    }]
                },
                options: {
                    responsive: true,
                    plugins: {
                        legend: {
                            display: true,
                            position: 'top'
                        },
                        title: {
                            display: true,
                            text: 'إحصائيات المواعيد (آخر 7 أيام)'
                        }
                    },
                    scales: {
                        y: {
                            beginAtZero: true
                        }
                    }
                }
            });
        },
        error: function () {
            toastr.error("فشل في تحميل البيانات.")
        }
    });
});
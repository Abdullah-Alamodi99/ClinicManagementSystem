
$(document).ready(function () {
    const clinicTz = 'Asia/Riyadh';

    $('#tblAudits').DataTable({
        language: {
            url: '/lib/datatables/i18n/ar.json',
        },
        ajax: { url: '/Admin/Audit/GetAudits' },
        columns: [
            { className: 'control', orderable: false, data: null, defaultContent: '', title: '' },
            { data: 'id' },
            { data: 'appointmentId' },
            { data: 'action' },
            { data: 'performedByName' },
            {
                data: 'reason',
                render: function (data) {
                    return data ? data : 'لم يتم ذكر السبب';
                }
            },
            {
                data: 'performedAt',
                render: function (data) {
                    return window.formatClinicDate(data, true);
                        
                }
            }
        ],
        responsive: true,
        processing: true,
        pageLength: 10
    });
});
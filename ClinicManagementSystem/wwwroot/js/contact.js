
var dataTable;
$(document).ready(function () {
    dataTable = $('#tblData').DataTable({
        "initComplete": function () {
            $('.dataTables_filter input[type="search"]').addClass('form-control').attr('placeholder', 'أبحث هنا ...')
        },
        language: { url: '/lib/datatables/i18n/ar.json' },
        "ajax": { url: `/Admin/contact/getall` },
        "columns": [
            { className: 'control', orderable: false, data: null, defaultContent: '', title: '' },
            { data: 'id', visible: false },
            { data: 'name' },
            { data: 'email' },
            { data: 'message' },
            {
                data: 'submittedDate',
                render: function (data) {
                    return window.formatClinicDate(data, true);
                }
            },
            {
                data: null,
                render: function (data) {
                    return `<a href="mailto:${data.email}" class="btn btn-primary">
                              رد <i class="fas fa-reply"></i>
                            </a>`
                }
            }
        ],
        responsive: true,
        processing: true,
        pageLength: 10
    });
});

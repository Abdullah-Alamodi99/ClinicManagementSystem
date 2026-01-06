var dataTable;
$(document).ready(function () {

    const userInfo = $('#user-info');
    const currentRole = userInfo.data('role');
    const area = userInfo.data('area');
    const url = userInfo.data('url');

    dataTable = $('#tblData').DataTable({
        "initComplete": function () {
            $('.dataTables_filter input[type="search"]').addClass('form-control').attr('placeholder', 'أبحث هنا ...')
        },
        language: {
            url: '/lib/datatables/i18n/ar.json',
        },
        "ajax": {
            url: url ?? '/NurseArea/VitalSign/GetNurseVitalSigns',
        },
        "columns": [
            { className: 'control', orderable: false, data: null, defaultContent: '', title: '' },
            { data: 'medicalRecordId', visible: false },
            { data: 'appointmentId', visible: false },
            { data: 'bloodPressure' },
            { data: 'temperature' },
            { data: 'heartRate' },
            { data: 'weight' },
            { data: 'nurseNotes' },
            {
                data: null,
                render: function (data) {

                    return `<td class="text-center">
                    <div class="dropdown">
                        <button class="btn btn-sm btn-outline-primary dropdown-toggle" type="button" id="actionMenuButton-${data.id}"
                                data-bs-toggle="dropdown" aria-expanded="false">
                            <i class="fas fa-ellipsis-v"></i>
                        </button>
                        <ul class="dropdown-menu" aria-labelledby="actionMenuButton-${data.id}">
                            <li>
                                <a class="dropdown-item" href="/${area ?? 'nursearea'}/vitalsign/details?medcialRecordId=${data.medicalRecordId}">
                                    <i class="fas fa-eye text-info me-2"></i> عرض التفاصيل
                                </a>
                            </li>
                            <li>
                                <a class="dropdown-item" href="/${area ?? 'nursearea'}/vitalsign/addedit?medicalRecordId=${data.medicalRecordId}&appointmentId=${data.appointmentId}">
                                    <i class="fas fa-edit text-warning me-2"></i> تعديل
                                </a>
                            </li>                            
                        </ul>
                    </div>
                </td>`;
                },
            }
            ,
        ],
        responsive: true,
        processing: true,
        pageLength: 10

    });
});

var dataTable;
$(document).ready(function () {
    const apiUrl = $('#apiUrl').data('api-url');
    dataTable = $('#tblData').DataTable({
        "initComplete": function () {
            $('.dataTables_filter input[type="search"]').addClass('form-control').attr('placeholder', 'أبحث هنا ...')
        },
        language: {
            url: '/lib/datatables/i18n/ar.json',
        },
        "ajax": {
            url: apiUrl,
        },
        "columns": [
            { className: 'control', orderable: false, data: null, defaultContent: '', title: '' },
            { data: 'doctorId', visible: false, title:"DoctorId" },
            { data: 'patientId', visible: false, title: "PatientId" },
            { data: 'medicalRecordId', visible: false, title: "MedicalRecordId" },
            { data: 'nurseId', visible: false, title: "NurseId" },
            { data: 'nurseName' },
            { data: 'doctorName' },
            { data: 'patientName' },
            { data: 'bloodPressure' },
            {
                data: 'recordedAt',
                render: function (data) {
                    return window.formatClinicDate(data);
                }
            },
            { data: 'temperature' },
            { data: 'heartRate'},
            { data: 'weight' },
            { data: 'nurseNotes' },
            {
                data: null,
                render: function (data) {
                    return `<div class="dropdown">
                                <button class="btn btn-sm btn-outline-primary dropdown-toggle" data-bs-boundary="window"
                                        data-bs-display="static" type="button"
                                        id="actionMenu-${data.id}" data-bs-toggle="dropdown" aria-expanded="false">
                                    <i class="fas fa-ellipsis-v"></i>
                                </button>
                                <ul class="dropdown-menu" aria-labelledby="actionMenu-${data.id}">
                                    <li>
                                        <a class="dropdown-item" href="/Admin/Doctor/Details/${data.doctorId}">
                                            <i class="fas fa-user-md text-secondary me-2"></i> عرض الطبيب
                                        </a>
                                    </li>
                                    <li>
                                        <a class="dropdown-item" href="/Admin/Patient/Details/${data.patientId}">
                                            <i class="fas fa-user text-secondary me-2"></i> عرض المريض
                                        </a>
                                    </li>
                                    <li>
                                        <a class="dropdown-item" href="/Admin/Nurse/Details/${data.nurseId}">
                                            <i class="fa-solid fa-user-nurse text-secondary me-2"></i> عرض الممرض/ة
                                        </a>
                                    </li>
                                    <li><hr class="dropdown-divider"></li>
                                    <li>
                                        <a class="dropdown-item" href="/Admin/vitalsign/details?medcialRecordId=${data.medicalRecordId}">
                                            <i class="fas fa-heartbeat text-secondary me-2"></i> عرض القياس الحيوي
                                        </a>
                                    </li>
                                </ul>
                            </div>`
                }
            }
        ],
        responsive: true,
        processing: true,
        pageLength: 10

    });
});

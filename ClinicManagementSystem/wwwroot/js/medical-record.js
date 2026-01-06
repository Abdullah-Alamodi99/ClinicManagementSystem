let dataTable;

$(document).ready(function () {
    const userInfo = $('#user-info');

    const currentRole = userInfo.data('role');
    const area = userInfo.data('area');
    const url = userInfo.data('url');
    const roleConfigs = userInfo.data('role-config'); // dynamic role config

    if (!currentRole || !url || !roleConfigs || !roleConfigs[currentRole]) {
        console.error("Invalid role or missing role configuration.");
        return;
    }

    const config = roleConfigs[currentRole];

    // Common columns
    let columns = [
        { className: 'control', orderable: false, data: null, defaultContent: '', title: '' },
        { data: "id", visible: false, title: "Id" },
        { data: "doctorId", visible: false, title: "DoctorId" },
        { data: "patientId", visible: false, title: "PatientId" },
        { data: "appointmentId", visible: false, title: "AppointmentId" },
    ];

    if (config.showPatient) columns.push({ data: 'patientName', title: "اسم المريض" });
    if (config.showDoctor) columns.push({ data: 'doctorName', title: "اسم الطبيب" });


    columns.push(
        { data: 'diagnosis', title: "التشخيص" },
        { data: 'visitDescription', title: "وصف الزيارة" },
        {
            data: 'visitDateTime',
            title: "تاريخ ووقت الزيارة",
            render: function (data) {
                return window.formatClinicDate(data, includeTime = true);
            }
        }
    );

    // Actions column
    columns.push({
        data: null,
        title: "إجراءات",
        render: function (data) {
            let dropdown = `
                <div class="dropdown">
                    <button class="btn btn-sm btn-outline-primary dropdown-toggle" type="button"
                            id="actionMenu-${data.id}" data-bs-toggle="dropdown" aria-expanded="false">
                        <i class="fas fa-ellipsis-v"></i>
                    </button>
                    <ul class="dropdown-menu" aria-labelledby="actionMenu-${data.id}">`;

            if (config.actions.includes("view")) {
                dropdown += `<li>
                                <a class="dropdown-item" href="/${area}/MedicalRecord/Details/${data.id}">
                                    <i class="fas fa-eye text-info me-2"></i> عرض التفاصيل
                                </a>
                             </li>`;
            }
            if (config.actions.includes("view vitalsign")) {
                dropdown += `<li>
                                <a class="dropdown-item" href="/${area}/VitalSign/Details?medcialRecordId=${data.id}">
                                    <i class="fas fa-heart text-info me-2"></i> عرض السجل الحيوي
                                </a>
                             </li>`;
            }

            if (config.actions.includes("edit")) {
                dropdown += `<li>
                                <a class="dropdown-item" href="/${area}/MedicalRecord/AddEdit?Id=${data.id}">
                                    <i class="fas fa-edit text-warning me-2"></i> تعديل
                                </a>
                             </li>`;
            }
            if (config.actions.includes("view doctor")) {
                dropdown += `<li><hr class="dropdown-divider"></li>
                            <li>
                                <a class="dropdown-item" href="/${area}/Doctor/Details/${data.doctorId}">
                                    <i class="fas fa-user-md text-secondary me-2"></i> عرض الطبيب
                                </a>
                            </li>`;
            }

            if (config.actions.includes("view patient")) {
                dropdown += `<li>
                                <a class="dropdown-item" href="/${area}/Patient/Details/${data.patientId}">
                                    <i class="fas fa-user text-secondary me-2"></i> عرض المريض
                                </a>
                            </li>`;
            }

            if (config.actions.includes("prescription")) {
                dropdown += `<li><hr class="dropdown-divider"></li>
                            <li>
                                <a class="dropdown-item" href="/${area}/Prescription/AddEdit?medicalRecordId=${data.id}">
                                    <i class="fas fa-prescription-bottle text-success me-2"></i> أضافة وصفة طبية
                                </a>
                             </li>`;
            }

            if (config.actions.includes("delete")) {
                dropdown += `<li><hr class="dropdown-divider"></li>
                            <li>
                                <a href="#" class="dropdown-item delete-record" onClick="SoftDelete('/${area}/MedicalRecord/SoftDelete/${data.id}')">
                                    <i class="fas fa-trash-alt text-danger me-2"></i> حذف
                                </a>
                             </li>`;
            }

            dropdown += `</ul></div>`;
            return dropdown;
        }
    });

    // Initialize DataTable
    dataTable = $('#tblData').DataTable({
        initComplete: function () {
            $('.dataTables_filter input[type="search"]')
                .addClass('form-control')
                .attr('placeholder', 'أبحث هنا ...');
        },
        language: { url: '/lib/datatables/i18n/ar.json' },
        ajax: { url: url },
        columns: columns,
        responsive: true,
        processing: true,
        pageLength: 10
    });
});
function SoftDelete(url) {
    Swal.fire({
        title: "هل أنت متأكد؟",
        text: "بمجرد حذف السجل الطبي، لا يمكنك التراجع عن هذا الإجراء.",
        input: 'text',
        inputPlaceholder: 'سبب الحذف مطلوب',
        icon: "warning",
        showCancelButton: true,
        confirmButtonColor: "#3085d6",
        cancelButtonColor: "#d33",
        cancelButtonText: "إلغاء",
        confirmButtonText: "نعم، حذف",
        preConfirm: (value) => {
            if (!value) {
                Swal.showValidationMessage('السبب مطلوب لحذف السجل الطبي');
            }
            return value
        }
    }).then(result => {
        if (result.isConfirmed) {
            const reason = result.value;
            const urlWithParams = `${url}?reason=${encodeURIComponent(reason)}`;
            $.ajax({
                url: urlWithParams,
                type: "PUT",
                success: function (data) {
                    dataTable.ajax.reload();
                    data.success ? toastr.success(data.message) : toastr.error(data.message);
                },
                error: () => toastr.error("حدث خطأ أثناء الاتصال بالخادم.")
            });
        }
    });
}

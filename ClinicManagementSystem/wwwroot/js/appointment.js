var dataTable;

$(document).ready(function () {
    const AppointmentStatusBadge = {
        "مكتمل": "badge bg-success",
        "ملغي": "badge bg-danger",
        "تم تسجيل الوصول": "badge bg-warning text-dark",
        "مؤكد": "badge bg-primary"
    };

    const appointmentStatus = {
        0: "مؤكد",
        1: "ملغي",
        2: "تم تسجيل الوصول",
        3: "مكتمل"
    };

    const Status = {
        'Confirmed': 0,
        'Cancelled': 1,
        'NoShow': 2,
        'Completed': 3
    };

    const userInfo = $('#user-info');
    const currentRole = userInfo.data('role');
    const area = userInfo.data('area');
    const url = userInfo.data('url');
    const roleConfigs = userInfo.data('role-config'); // dynamic role config
    const autoLoad = $('#user-info').data('autoload') === true || $('#user-info').data('autoload') === "true";

    if (!currentRole || !url || !roleConfigs || !roleConfigs[currentRole]) {
        console.error("Invalid role or missing role configuration.");
        return;
    }

    const config = roleConfigs[currentRole];

    let columns = [
        { className: 'control', orderable: false, data: null, defaultContent: '', title: '' },
        { data: "id",title: "رقم الموعد" },
        { data: "doctorId", visible: false, title: "DoctorId" },
        { data: "patientId", visible: false, title: "PatientId" },
        { data: "medicalRecordId", visible: false, title: "MedicalRecordId" },
    ]

    if (config.showDoctor) columns.push({ data: "doctorName", title: "أسم الدكتور" });
    if (config.showPatient) columns.push({ data: "patientName", title: "أسم المريض" });

    // common coloumns
    columns.push(
        {
            data: 'dateTime',
            title:"تاريخ الموعد",
            render: function (data) {
                return window.formatClinicDate(data, true);
            }
        }
    );
    columns.push(
        {
            data: 'status',
            title:"حالة الموعد",
            render: function (data) {
                const statusText = appointmentStatus[data] || "غير معروف";
                const badgeClass = AppointmentStatusBadge[statusText] || "badge bg-secondary";
                return `<span class="${badgeClass} appointment-status">${statusText}</span>`;
            }
        }
    );

    columns.push({
        data: null,
        title: "إجراءات",
        render: function (data) {
            let dropdown = `
                <div class="dropdown">
                    <button class="btn btn-sm btn-outline-primary dropdown-toggle" data-bs-boundary="window"
                            data-bs-display="static" type="button"
                            id="actionMenu-${data.id}" data-bs-toggle="dropdown" aria-expanded="false">
                        <i class="fas fa-ellipsis-v"></i>
                    </button>
                    <ul class="dropdown-menu" aria-labelledby="actionMenu-${data.id}">`;

            if (config.actions.includes("view")) {
                dropdown += `<li>
                                <a class="dropdown-item" href="/${area}/Appointment/Details/${data.id}">
                                    <i class="fas fa-eye text-info me-2"></i> عرض التفاصيل
                                </a>
                            </li>`;
            };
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
            if (config.actions.includes("reschedule")) {
                dropdown += `<li>
                                <a class="dropdown-item ${data.status !== Status.Confirmed ? 'disabled' : ''}" href="/${area}/Appointment/Reschedule/${data.id}">
                                    <i class="fas fa-edit text-warning me-2"></i> تعديل
                                </a>
                            </li>`;
            }
            if (config.actions.includes("cancel")) {
                dropdown += `<li>
                                <a class="dropdown-item ${data.status !== Status.Confirmed ? 'disabled' : ''}" 
                                   href="#"
                                   onclick="appointmentActions.Cancel('/SharedAppointment/Cancel/${data.id}', ${currentRole == 'Admin'})">
                                    <i class="fa-solid fa-xmark-circle text-danger me-2"></i> إلغاء الموعد
                                </a>
                            </li>`;
            }
            if (config.actions.includes("soft delete")) {
                dropdown += `<li><hr class="dropdown-divider"></li>
                            <li>
                                <a class="dropdown-item" href="#" onclick="appointmentActions.SoftDelete('/SharedAppointment/SoftDelete/${data.id}')">
                                    <i class="fas fa-trash-alt text-danger me-2"></i> حذف
                                </a>
                            </li>`;
            }
            if (config.actions.includes("hard delete")) {
                dropdown += `<li><hr class="dropdown-divider"></li>
                            <li>
                                <a class="dropdown-item text-danger" href="#" onclick="appointmentActions.HardDelete('/Admin/Appointment/HardDelete/${data.id}')">
                                    <i class="fas fa-skull-crossbones me-2"></i> حذف نهائي
                                </a>
                            </li>`;
            }

            if (config.actions.includes('add medical record')) {
                dropdown += `<li><hr class="dropdown-divider"></li>
                            <li>
                                <a class="dropdown-item" href="/${area}/medicalrecord/addedit?appointmentId=${data.id}">
                                    <i class="fa-solid fa-file-medical text-success me-2"></i> أضافة سجل طبي
                                </a>
                            </li>`;
            }

            if (config.actions.includes('add/edit vitalsign')) {
                dropdown += `<li><hr class="dropdown-divider"></li>
                            <li>
                                <a class="dropdown-item" href="/${area ?? "NurseArea"}/vitalsign/addedit?medicalRecordId=${data.medicalRecordId}&appointmentId=${data.id}">
                                    <i class="fa-solid fa-prescription-bottle-medical text-primary me-2"></i> أضافة/تعديل القياس الحيوي
                                </a>
                            </li>`;
            }
            if (config.actions.includes('view vitalsign')) {
                dropdown += `<li><hr class="dropdown-divider"></li>
                            <li>
                                <a class="dropdown-item" href="/${area ?? "NurseArea"}/vitalsign/details?medcialRecordId=${data.medicalRecordId}">
                                    <i class="fas fa-heartbeat text-secondary me-2"></i> عرض القياس الحيوي
                                </a>
                            </li>`;
            }

            dropdown += `</ul></div>`;
            return dropdown;
        }
    })

    dataTable = $('#tblData').DataTable({
        ajax: autoLoad ? { url: url } : null,
        columns: columns,
        initComplete: function () {
            $('.dataTables_filter input[type="search"]').addClass('form-control').attr('placeholder', 'أبحث هنا ...');
        },
        language: { url: '/lib/datatables/i18n/ar.json' },
        responsive: true,
        processing: true,
        pageLength: 10
    });

    $('#btnRefreshAppointments').on('click', function () {
        const btn = $(this);
        btn.prop('disabled', true).html('<i class="fa-solid fa-spinner fa-spin me-2"></i> جاري التحديث...');

        if (!dataTable.ajax.url()) {
            dataTable.ajax.url(url);
        }

        dataTable.ajax.reload(() => {
            btn.prop('disabled', false).html('<i class="fa-solid fa-rotate-right me-2"></i> تحديث');
        }, false);
    });

});

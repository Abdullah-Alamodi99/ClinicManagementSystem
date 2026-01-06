var dataTable;

$(document).ready(function () {

    const listFilter = {
        'All': 0,
        'Upcoming': 1,
        'Past': 2,
    };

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

    let columns = [
        { className: 'control', orderable: false, data: null, defaultContent: '', title: '' },
        { data: 'id', visible: false, title: 'رقم المريض' },
        { data: 'medicalRecordId', visible: false },
        { data: 'name', title:'أسم المريض' },
    ]

    if (config.showNationalNo) {
        columns.push({ data: 'nationalNo', title:'الرقم الوطني' });
    }

    columns.push(
        {
            data: 'dateOfBirth',
            render: function (data) {
                return window.formatClinicDate(data);
            },
            title: 'تاريخ الميلاد'
        },
        {
            data: 'gender',
            render: function (data) {
                return data == 'm' ? 'ذكر' : data == 'f' ? 'أنثى' : 'غير محدد';
            },
            title: 'الجنس'
        },
        { data: 'medicalHistory', title: 'التاريخ الطبي' },
        { data: 'phoneNumber', title:'الهاتف' }
    );

    columns.push({
        data: null,
        title: 'الإجراءات',
        render: function (data) {
            const isActive = data.isActive;
            const toggleLabel = isActive ? "تجميد الحساب" : "تفعيل الحساب";
            const toggleIcon = isActive ? "fa-user-slash text-danger" : "fa-user-check text-success";

            let dropdown = `
                <div class="dropdown">
                    <button class="btn btn-sm btn-outline-primary dropdown-toggle" data-bs-boundary="window"
                            data-bs-display="static" type="button"
                            id="actionMenu-${data.id}" data-bs-toggle="dropdown" aria-expanded="false">
                        <i class="fas fa-ellipsis-v"></i>
                    </button>
                    <ul class="dropdown-menu" aria-labelledby="actionMenu-${data.id}">`;

            if (config.actions.includes('view')) {
                dropdown += `<li>
                                <a class="dropdown-item" href="/${area}/patient/details/${data.id}">
                                    <i class="fas fa-eye text-info me-2"></i> عرض التفاصيل
                                </a>
                            </li>`;
            }
            if (config.actions.includes('edit')) {
                dropdown += `<li>
                                <a class="dropdown-item" href="/${area}/patient/edit/${data.id}">
                                    <i class="fas fa-edit text-warning me-2"></i> تعديل
                                </a>
                            </li>`;
            }
            if (config.actions.includes('toggleActive')) {
                dropdown += `<!-- Activate / Deactivate -->
                            <li>
                                <a class="dropdown-item" href="javascript:void(0);" onclick="toggleActive('/${area}/Patient/ToggleActive/${data.id}',${data.isActive})">
                                    <i class="fas ${toggleIcon} me-2"></i> ${toggleLabel}
                                </a>
                            </li>`;
            }
            if (config.actions.includes('view appointments')) {
                dropdown += `<li><hr class="dropdown-divider"></li>
                            <li>
                                <a class="dropdown-item" href="/${area}/appointment/PatientAppointments?patientId=${data.id}">
                                    <i class="fa-solid fa-calendar-days text-primary me-2"></i> المواعيد
                                </a>
                            </li>`; 
            }
            if (config.actions.includes('book appointment')) {
                dropdown += `<li>
                                <a class="dropdown-item" href="/${area}/appointment/book?PatientId=${data.id}">
                                    <i class="fa-solid fa-calendar-plus text-success me-2"></i> حجز موعد
                                </a>
                            </li>
                            <li><hr class="dropdown-divider"></li>`;
            }

            if (config.actions.includes('view medical records')) {
                dropdown += `<li>
                                <a class="dropdown-item" href="/${area}/medicalrecord/patientmedicalrecords?patientId=${data.id}">
                                    <i class="fa-solid fa-file-medical me-2"></i> السجلات الطبية
                                </a>
                            </li>`;
            }
            if (config.actions.includes('view prescriptions')) {
                dropdown += `<li><hr class="dropdown-divider"></li>
                             <li>
                                <a class="dropdown-item" href="/${area}/prescription/patientprescriptions?patientId=${data.id}">
                                    <i class="fa-solid fa-prescription-bottle-medical text-primary me-2"></i> الوصفات الطبية
                                </a>
                            </li>`;
            }

            if (config.actions.includes('add/edit vital sign')) {
                dropdown += `<li><hr class="dropdown-divider"></li>
                             <li>
                                <a class="dropdown-item" href="/${area ?? "NurseArea"}/vitalsign/addedit?medicalRecordId=${data.medicalRecordId}&appointmentId=${data.appointmentId}">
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
            if (config.actions.includes('check-in')) {
                dropdown += `<li><hr class="dropdown-divider"></li>
                            <li>
                                <a class="dropdown-item" href="javascript:void(0);" 
                                   onclick="CheckIn('/${area ?? "NurseArea"}/appointment/checkin?appointmentId=${data.appointmentId}')">
                                    <i class="fa-solid fa-user-check text-success me-2"></i> تسجيل الوصول
                                </a>
                            </li>
                            `;
            }

            dropdown += `</ul></div>`;
            return dropdown;
        }
    })

    dataTable = $('#tblData').DataTable({
        "initComplete": function () {
            $('.dataTables_filter input[type="search"]')
                .addClass('form-control')
                .attr('placeholder', 'أبحث هنا ...');
        },
        language: {
            url: '/lib/datatables/i18n/ar.json',
        },
        "ajax": { url: url },
        "columns": columns,
        responsive: true,
        processing: true,
        pageLength: 10
    });
});

function toggleActive(url, isActive) {
    // Decide action text based on current status
    const action = isActive ? "تجميد" : "تفعيل";

    Swal.fire({
        title: `هل أنت متأكد من ${action} الحساب؟`,
        text: `بمجرد تأكيد هذا، سيتم ${action} الحساب ولن يمكنك التراجع إلا بإعادة تغييره لاحقًا.`,
        icon: "warning",
        showCancelButton: true,
        confirmButtonColor: "#3085d6",
        cancelButtonColor: "#d33",
        cancelButtonText: "إلغاء",
        confirmButtonText: `نعم، ${action} الحساب`
    }).then((result) => {
        if (result.isConfirmed) {
            $.ajax({
                url: url,
                type: "PUT",
                success: function (data) {
                    dataTable.ajax.reload();
                    if (data.success) {
                        toastr.success(data.message);
                    } else {
                        toastr.error(data.message);
                    }
                },
                error: function () {
                    toastr.error("حدث خطأ أثناء محاولة الاتصال بالخادم.");
                }
            });
        }
    });
}
function CheckIn(url) {

    Swal.fire({
        title: "تأكيد الوصول",
        text: "بمجرد تأكيد هذا الإجراء، سيتم تسجيل حضور المريض ولا يمكن التراجع إلا بتغيير الحالة لاحقًا.",
        icon: "warning",
        showCancelButton: true,
        confirmButtonColor: "#3085d6",
        cancelButtonColor: "#d33",
        cancelButtonText: "إلغاء",
        confirmButtonText: "نعم، تأكيد الوصول"
    }).then((result) => {
        if (result.isConfirmed) {
            $.ajax({
                url: url,
                type: "PUT",
                success: function (data) {
                    dataTable.ajax.reload();
                    if (data.success) {
                        toastr.success(data.message);
                    } else {
                        toastr.error(data.message);
                    }
                },
                error: function () {
                    toastr.error("حدث خطأ أثناء محاولة الاتصال بالخادم.");
                }
            });
        }
    });
}

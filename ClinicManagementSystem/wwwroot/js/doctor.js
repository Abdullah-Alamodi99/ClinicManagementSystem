var dataTable;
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

    let columns = [
        { className: 'control', orderable: false, data: null, defaultContent: '', title: '' },
        { data: 'id', visible: false, title: 'رقم الدكتور' },
        { data: 'name', title: 'أسم الدكتور' },
        { data: 'specialization', title: 'التخصص الطبي' },
        { data: 'about', title: 'نبذة عن الطبيب' },
        { data: 'departmentName', title: 'القسم' },
    ]

    if (config.showNationalNo) columns.push({ data: 'nationalNo', title:'الرقم الوطني' });
    if (config.showDateOfBirth) columns.push({
        data: 'dateOfBirth',
        render: function (data) {
            return window.formatClinicDate(data);
        },
        title: 'تاريخ الميلاد'
    });
    if (config.showPhoneNo) columns.push({ data: 'phoneNumber', title:'الهاتف' });
    if (config.showAccountStatus) columns.push({
        data: 'isActive',
        render: function (data, type, row) {
            if (type === 'display') {
                return data
                    ? `<i class="fas fa-toggle-on fa-lg text-success cursor-pointer" onclick="toggleActive('/Admin/Doctor/ToggleActive/${row.id}',${data})"></i>`
                    : `<i class="fas fa-toggle-off fa-lg text-danger cursor-pointer" onclick="toggleActive('/Admin/Doctor/ToggleActive/${row.id}',${data})"></i>`;
            }
            return data;
        },
        title: 'حالة الحساب'
    });

    columns.push({
        data: 'gender',
        render: function (data) {
            return data == 'm' ? 'ذكر' : data == 'f' ? 'أنثى' : 'غير محدد';
        },
        title: 'الجنس'
    });

    columns.push({
        data: null,
        title: 'الإجراءات',
        render: function (data) {
            var toggleLabel = data.isActive ? "تجميد الحساب" : "تفعيل الحساب";
            var toggleIcon = data.isActive ? "fa-user-slash text-danger" : "fa-user-slash text-success";

            let dropdown =`
                <div class="dropdown">
                    <button class="btn btn-sm btn-outline-primary dropdown-toggle" type="button" id="actionMenuButton-${data.id}"
                            data-bs-toggle="dropdown" aria-expanded="false">
                        <i class="fas fa-ellipsis-v"></i>
                    </button>
                    <ul class="dropdown-menu" aria-labelledby="actionMenuButton-${data.id}">`;

            if (config.actions.includes("view")) {
                dropdown += `<li>
                                <a class="dropdown-item" href="/${area}/doctor/details/${data.id}">
                                    <i class="fas fa-eye text-info me-2"></i> عرض التفاصيل
                                </a>
                            </li>`
            };
            if (config.actions.includes("edit")) {
                dropdown += `<li>
                                <a class="dropdown-item" href="/admin/doctor/edit/${data.id}">
                                    <i class="fas fa-edit text-warning me-2"></i> تعديل
                                </a>
                            </li>`;
            }
            if (config.actions.includes("toggle active")) {
                dropdown += `<li>
                                <a class="dropdown-item" href="javascript:void(0);" onclick="toggleActive('/Admin/Doctor/ToggleActive/${data.id}',${data.isActive})">
                                    <i class="fas ${toggleIcon} me-2"></i> ${toggleLabel}
                                </a>
                            </li>`;
            }
            if (config.actions.includes("view apppointments")) {
                dropdown += `<li>
                            <hr class="dropdown-divider">
                            </li>
                            <li>
                                <a class="dropdown-item" href="/${area}/appointment/doctorappointments?doctorId=${data.id}">
                                    <i class="fas fa-calendar-alt text-success me-2"></i> المواعيد
                                </a>
                            </li>`;
            }

            dropdown += `</ul></div>`;
            return dropdown;
        }
    });

    dataTable = $('#tblData').DataTable({
        "initComplete": function () {
            $('.dataTables_filter input[type="search"]').addClass('form-control').attr('placeholder', 'أبحث هنا ...')
        },
        language: {
            url: '/lib/datatables/i18n/ar.json',
        },
        "ajax": {
            url: url,
        },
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

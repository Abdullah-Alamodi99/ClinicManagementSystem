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
            url: apiUrl ?? '/admin/nurse/getall',
        },
        "columns": [
            { className: 'control', orderable: false, data: null, defaultContent: '', title: '' },
            { data: 'id', visible: false },
            { data: 'licenseNumber' },
            { data: 'name'},
            { data: 'specialty'},
            {
                data: 'dateOfBirth',
                render: function (data) {
                    return window.formatClinicDate(data, includeTime = true);
                }
            },
            {
                data: 'gender',
                render: function (data) {
                    return data == 'm' ? 'ذكر' : data == 'f' ? 'أنثى' : 'غير محدد';
                }
            },
            {
                data: 'isActive',
                render: function (data, type, row) {
                    if (type === 'display') {
                        return data
                            ? `<i class="fas fa-toggle-on fa-lg text-success cursor-pointer" onclick="toggleActive('/Admin/Nurse/ToggleActive/${row.id}',${data})"></i>`
                            : `<i class="fas fa-toggle-off fa-lg text-danger cursor-pointer" onclick="toggleActive('/Admin/Nurse/ToggleActive/${row.id}',${data})"></i>`;
                    }
                    return data;
                }
            },
            {
                data: null,
                render: function (data) {

                    const isActive = data.isActive;
                    const toggleLabel = isActive ? "تجميد الحساب" : "تفعيل الحساب";
                    const toggleIcon = isActive ? "fa-user-slash text-danger" : "fa-user-check text-success";

                    return `<td class="text-center">
                    <div class="dropdown">
                        <button class="btn btn-sm btn-outline-primary dropdown-toggle" type="button" id="actionMenuButton-${data.id}"
                                data-bs-toggle="dropdown" aria-expanded="false">
                            <i class="fas fa-ellipsis-v"></i>
                        </button>
                        <ul class="dropdown-menu" aria-labelledby="actionMenuButton-${data.id}">
                            <li>
                                <a class="dropdown-item" href="/admin/nurse/details/${data.id}">
                                    <i class="fas fa-eye text-info me-2"></i> عرض التفاصيل
                                </a>
                            </li>
                            <li>
                                <a class="dropdown-item" href="/admin/nurse/edit/${data.id}">
                                    <i class="fas fa-edit text-warning me-2"></i> تعديل
                                </a>
                            </li>
                            <!-- Activate / Deactivate -->
                            <li>
                                <a class="dropdown-item" href="javascript:void(0);" onclick="toggleActive('/Admin/Nurse/ToggleActive/${data.id}',${data.isActive})">
                                    <i class="fas ${toggleIcon} me-2"></i> ${toggleLabel}
                                </a>
                            </li>
                            <li>
                                <hr class="dropdown-divider">
                            </li>
                            <li>
                                <a class="dropdown-item" href="/admin/nurse/NurseActivities?nurseId=${data.id}&today=true">
                                    <i class="fas fa-calendar-day text-primary me-2"></i> أنشطة اليوم
                                </a>
                            </li>

                            <li>
                                <a class="dropdown-item" href="/admin/nurse/NurseActivities?nurseId=${data.id}&today=false">
                                    <i class="fas fa-list text-secondary me-2"></i> جميع الأنشطة
                                </a>
                            </li>                           

                        </ul>
                    </div>
                </td>`;
                },
                width: "12%"
            }
            ,
        ],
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

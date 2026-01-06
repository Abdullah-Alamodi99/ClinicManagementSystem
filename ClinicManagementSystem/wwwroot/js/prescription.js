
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
        { data: 'id',visible: false },
        { data: 'doctorId',visible: false },
        { data: 'medicationName' },
        { data: 'dosage'},
        { data: 'frequency' },
        {
            data: 'prescripedStartDate',
            render: function (data) {
                return window.formatClinicDate(data, true);
            }
        },
        {
            data: 'prescripedEndDate',
            render: function (data) {
                return window.formatClinicDate(data, true);
            }
        },
        {
            data: 'statusString',
            render: function (status) {

                let badgeClass = '';

                switch (status) {
                    case 'نشطة':
                        badgeClass = 'badge bg-success';
                        break;
                    case 'منتهية':
                        badgeClass = 'badge bg-secondary';
                        break;
                    case 'ملغاة':
                        badgeClass = 'badge bg-danger';
                        break;
                }

                return `<span class="${badgeClass} prescription-status">${status}</span>`;
            }
        }
    ];

    columns.push({
        data: null,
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
                                <a class="dropdown-item" href="/${area}/Prescription/Details/${data.id}">
                                    <i class="fas fa-eye text-info me-2"></i> عرض التفاصيل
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
            } if (config.actions.includes("view medical record")) {
                dropdown += `<li><hr class="dropdown-divider"></li>
                             <li>
                                <a class="dropdown-item" href="/${area}/MedicalRecord/Details/${data.medicalRecordID}">
                                    <i class="fas fa-eye text-info me-2"></i> عرض السجل الطبي
                                </a>
                             </li>`;
            }
            if (config.actions.includes("export")) {
                dropdown += `<li><hr class="dropdown-divider"></li>
                            <li>
                                <a class="dropdown-item" href="/${area}/Prescription/ExportPdf/${data.id}" target="_blank" onclick="toastr.success('تم تصدير الوصفة الطبية بنجاح')">
                                    <i class="fas fa-file-pdf text-danger me-2"></i> تصدير إلى PDF
                                </a>
                            </li>`;
            }
            if (config.actions.includes("soft delete")) {
                dropdown += `<li><hr class="dropdown-divider"></li>
                            <li>
                                <a class="dropdown-item" href="#" onClick="SoftDelete('/${area}/Prescription/SoftDelete/${data.id}')">
                                    <i class="fas fa-trash-alt text-danger me-2"></i> حذف
                                </a>
                            </li>`;
            }

            if (config.actions.includes("cancel")) {
                dropdown += `<li><hr class="dropdown-divider"></li>
                            <li>
                                <a class="dropdown-item" href="#" onClick="Cancel('/${area}/Prescription/Cancel/${data.id}')">
                                    <i class="fa-solid fa-xmark-circle text-danger me-2"></i> إلغاء الوصفة الطبية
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
            url: '/lib/datatables/i18n/ar.json'
        },
        "ajax": { url: url },
        "columns": columns,
        responsive: true,
        processing: true,
        pageLength: 10
    });
});


function SoftDelete(url) {
    Swal.fire({
        title: "هل أنت متأكد",
        text: "بمجرد تنفيذ أمر حذف الوصفة الطبية، لا يمكنك التراجع عن هذا",
        input: "text",
        inputPlaceholder: 'سبب الحذف مطلوب',
        icon: "warning",
        showCancelButton: true,
        confirmButtonColor: "#3085d6",
        cancelButtonColor: "#d33",
        cancelButtonText: "الغاء",
        confirmButtonText: "نعم، حذف",
        preConfirm: (value) => {
            if (!value) {
                Swal.showValidationMessage('السبب مطلوب لحذف الوصفة الطبية');
            }
            return value
        }
    }).then((result) => {
        if (result.isConfirmed) {
            const reason = result.value;
            const urlWithParams = `${url}?reason=${encodeURIComponent(reason)}`;
            $.ajax({
                url: urlWithParams,
                type: "PUT",
                success: function (data) {
                    dataTable.ajax.reload();
                    if (data.success) {
                        toastr.success(data.message);
                        window.notifications.refreshUnreadCount();
                        window.notifications.refreshFragment();
                    } else {
                        toastr.error(data.message);
                    }
                },
                error: function (data) {
                    toastr.error("حدث خطأ أثناء محاولة الاتصال بالخادم.");
                }
            })
        }
    });
}
function Cancel(url) {
    Swal.fire({
        title: "هل أنت متأكد",
        text: "بمجرد تنفيذ أمر ألغاء الوصفة الطبية، لا يمكنك التراجع عن هذا",
        input: "text",
        inputPlaceholder: 'سبب الالغاء مطلوب',
        icon: "warning",
        showCancelButton: true,
        confirmButtonColor: "#3085d6",
        cancelButtonColor: "#d33",
        cancelButtonText: "الغاء",
        confirmButtonText: "نعم، إلغاء",
        preConfirm: (value) => {
            if (!value) {
                Swal.showValidationMessage('السبب مطلوب لالغاء الوصفة الطبية');
            }
            return value
        }
    }).then((result) => {
        if (result.isConfirmed) {
            const reason = result.value;
            const urlWithParams = `${url}?reason=${encodeURIComponent(reason)}`;
            $.ajax({
                url: urlWithParams,
                type: "PUT",
                success: function (data) {
                    dataTable.ajax.reload();
                    if (data.success) {
                        toastr.success(data.message);
                        window.notifications.refreshUnreadCount();
                        window.notifications.refreshFragment();
                    } else {
                        toastr.error(data.message);
                    }
                },
                error: function (data) {
                    toastr.error("حدث خطأ أثناء محاولة الاتصال بالخادم.");
                }
            })
        }
    });
}
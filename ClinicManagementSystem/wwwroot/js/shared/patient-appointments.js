var dataTable;

$(document).ready(function () {

    const AppointmentStatusBadge = {
        "مكتمل": "badge bg-success",
        "ملغي": "badge bg-danger",
        "مؤكد": "badge bg-primary"
    };

    const appointmentStatus = {
        0: "مؤكد",
        1: "ملغي",
        2: "لم يحضر",
        3: "مكتمل"
    };

    const Status = {
        Confirmed: 0,
        Canceled: 1,
        NoShow: 2,
        Completed: 3
    };

    const url = $('#user-info').data('url');
    const areaName = $('#user-info').data('area');
    const role = $('#user-info').data('role');
    const Roles = {
        Admin: $('#user-info').data('admin-role'),
        Doctor: $('#user-info').data('doctor-role')
    };
    const autoLoad = $('#user-info').data('autoload') === true || $('#user-info').data('autoload') === "true";
    const nameColumn =
        role === Roles.Doctor
            ? { data: 'patientName', width: "20%" }
            : { data: 'doctorName', width: "20%" };

    dataTable = $('#tblData').DataTable({
        initComplete: function () {
            $('.dataTables_filter input[type="search"]')
                .addClass('form-control')
                .attr('placeholder', 'أبحث هنا ...');
        },
        language: {
            url: "https://cdn.datatables.net/plug-ins/1.13.6/i18n/ar.json",
        },
        ajax: autoLoad ? { url: url } : null,
        columns: [
            { data: 'id', width: "15%" },
            nameColumn,
            {
                data: 'dateTime',
                width: "20%",
                render: function (data) {
                    const clinicTz = 'Asia/Riyadh';
                    return `<span style="direction:ltr; text-align:right; display:block;">
                                ${window.formatClinicDate(data, clinicTz)}
                            </span>`;
                }
            },
            {
                data: 'status',
                width: "15%",
                render: function (data) {
                    const statusText = appointmentStatus[data] || "غير معروف";
                    const badgeClass = AppointmentStatusBadge[statusText] || "badge bg-secondary";
                    return `<span class="${badgeClass} appointment-status">${statusText}</span>`;
                }
            },
            {
                data: null,
                width: "10%",
                render: function (data) {
                    let dropdown = `
                        <td class="text-center position-relative">
                            <div class="dropdown">
                                <button class="btn btn-sm btn-outline-primary dropdown-toggle" type="button" id="actionMenuButton-${data.id}"
                                        data-bs-toggle="dropdown" data-bs-boundary="viewport" aria-expanded="false">
                                    <i class="fas fa-ellipsis-v"></i>
                                </button>
                                <ul class="dropdown-menu dropdown-menu-end" aria-labelledby="actionMenuButton-${data.id}">
                                    <li>
                                        <a class="dropdown-item" href="/${areaName}/appointment/details/${data.id}">
                                            <i class="fas fa-eye text-info me-2"></i> عرض التفاصيل
                                        </a>
                                    </li>`;

                    // --- Admin & Doctor Shared Actions ---
                    if (data.status === Status.Confirmed) {
                        dropdown += `
                            <li>
                                <a class="dropdown-item" href="/${areaName}/appointment/reschedule/${data.id}">
                                    <i class="fas fa-edit text-warning me-2"></i> تعديل
                                </a>
                            </li>
                            <li><hr class="dropdown-divider"></li>
                            <li>
                                <a class="dropdown-item" href="#" onclick="appointmentActions.Cancel('/SharedAppointment/Cancel/${data.id}')">
                                    <i class="fa-solid fa-xmark-circle text-danger me-2"></i> إلغاء الموعد
                                </a>
                            </li>
                            <li>
                                <a class="dropdown-item" href="#" onclick="appointmentActions.SoftDelete('/SharedAppointment/SoftDelete/${data.id}')">
                                    <i class="fas fa-trash-alt text-danger me-2"></i> حذف
                                </a>
                            </li>`;
                    } else {
                        dropdown += `
                            <li>
                                <a class="dropdown-item disabled" href="/${areaName}/appointment/reschedule/${data.id}">
                                    <i class="fas fa-edit text-warning me-2"></i> تعديل
                                </a>
                            </li>
                            <li><hr class="dropdown-divider disabled"></li>
                            <li>
                                <a class="dropdown-item" href="#" onclick="appointmentActions.Cancel('/SharedAppointment/Cancel/${data.id}')">
                                    <i class="fa-solid fa-xmark-circle text-danger me-2"></i> إلغاء الموعد
                                </a>
                            </li>
                            <li>
                                <a class="dropdown-item disabled" href="#" onclick="appointmentActions.SoftDelete('/SharedAppointment/SoftDelete/${data.id}')">
                                    <i class="fas fa-trash-alt text-danger me-2"></i> حذف
                                </a>
                            </li>`;
                    }

                    // --- Doctor-specific Action ---
                    if (role === Roles.Doctor) {
                        dropdown += `<li><hr class="dropdown-divider"></li>
                            <li>
                                <a class="dropdown-item ${data.status === Status.Completed ? 'disabled' : ''}" 
                                   href="/DoctorArea/MedicalRecord/AddEdit?appointmentId=${data.id}">
                                    <i class="fas fa-notes-medical me-2"></i> أضافة سجل طبي
                                </a>
                            </li>`;
                    }

                    // --- Admin-specific Action ---
                    if (role === Roles.Admin) {
                        dropdown += `<li><hr class="dropdown-divider"></li>
                            <li>
                                <a class="dropdown-item" href="/Admin/Doctor/Details/${data.doctorId}">
                                    <i class="fas fa-user-md text-secondary me-2"></i> عرض الطبيب
                                </a>
                            </li>
                            <li><hr class="dropdown-divider"></li>
                            <li>
                                <a class="dropdown-item text-danger" href="#" onclick="appointmentActions.HardDelete('/SharedAppointment/HardDelete/${data.id}')">
                                    <i class="fas fa-skull-crossbones me-2"></i> حذف نهائي
                                </a>
                            </li>`;
                    }

                    dropdown += `
                                </ul>
                            </div>
                        </td>`;
                    return dropdown;
                }
            }
        ]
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

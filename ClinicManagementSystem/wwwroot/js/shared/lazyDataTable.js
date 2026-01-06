// wwwroot/js/lazyDataTable.js

/**
 * Initializes a lazy-loaded DataTable with refresh button.
 * @param {Object} options - Configuration options.
 * @param {string} options.tableId - The ID of the table element.
 * @param {string} options.refreshBtnId - The ID of the refresh button.
 * @param {string} options.apiUrl - The URL to fetch data from.
 * @param {Array} options.columns - The DataTables columns definition.
 * @param {Object} [options.language] - Optional language overrides.
 */
function initializeLazyDataTable(options) {
    const {
        tableId,
        refreshBtnId,
        apiUrl,
        columns,
        language = {}
    } = options;

    const $btn = $(`#${refreshBtnId}`);
    const $table = $(`#${tableId}`);
    const $spinner = $(`#${tableId}Loading`);
    const $placeholder = $(`#${tableId}Placeholder`);
    const $container = $(`#${tableId}Container`);

    let tableInstance;

    // Merge default Arabic localization
    const defaultLanguage = {
        emptyTable: "لا توجد بيانات متاحة",
        search: "بحث:",
        lengthMenu: "عرض _MENU_ مدخلات",
        paginate: {
            first: "الأول",
            last: "الأخير",
            next: "التالي",
            previous: "السابق"
        }
    };

    const tableLanguage = { ...defaultLanguage, ...language };

    $btn.on('click', function () {
        // Disable button and show spinner
        $btn.prop('disabled', true).html('<i class="fas fa-spinner fa-spin me-1"></i> جارٍ التحديث...');
        $placeholder.addClass('d-none');
        $spinner.removeClass('d-none');
        $container.addClass('d-none');

        if (!tableInstance) {
            // Initialize DataTable only once
            tableInstance = $table.DataTable({
                ajax: {
                    url: apiUrl,
                    dataSrc: ''
                },
                columns: columns,
                language: tableLanguage,
                initComplete: function () {
                    toggleUI(true);
                },
                error: function () {
                    toggleUI(false, true);
                }
            });
        } else {
            // Reload data
            tableInstance.ajax.reload(() => toggleUI(true), false);
        }
    });

    function toggleUI(success, error = false) {
        $spinner.addClass('d-none');
        $container.toggleClass('d-none', !success);
        $placeholder.toggleClass('d-none', success);

        if (error) {
            $placeholder.html('<p class="text-danger">حدث خطأ أثناء تحميل البيانات. حاول مرة أخرى.</p>');
        }

        // Re-enable the button
        $btn.prop('disabled', false)
            .html('<i class="fas fa-sync-alt me-1"></i> تحديث البيانات');
    }
}

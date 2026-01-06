(function () {
    function formatClinicDate(dateString, includeTime = false) {
        if (!dateString) return '';

        const date = new Date(dateString);
        if (isNaN(date)) return dateString;

        const year = date.getFullYear();
        const month = String(date.getMonth() + 1).padStart(2, "0");
        const day = String(date.getDate()).padStart(2, "0");

        let hours = date.getHours();
        const minutes = String(date.getMinutes()).padStart(2, "0");

        const period = hours >= 12 ? "م" : "ص";
        hours = hours % 12 || 12;

        if (includeTime)
            return `${year}-${month}-${day} ${hours}:${minutes} ${period}`;

        return `${year}-${month}-${day}`;
    }
    if (!window.formatClinicDate)
        window.formatClinicDate = formatClinicDate;

})();

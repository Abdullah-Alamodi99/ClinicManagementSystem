$(document).ready(function () {
    const collapsibleSections = document.querySelectorAll('.info-section.collapsible');

    collapsibleSections.forEach(section => {
        section.addEventListener('click', function () {
            this.classList.toggle('collapsed');

            const content = this.querySelector('.section-content');
            if (this.classList.contains('collapsed')) {
                content.style.maxHeight = '0';
                content.style.opacity = '0';
            } else {
                content.style.maxHeight = content.scrollHeight + 'px';
                content.style.opacity = '1';
            }
        });
    });
});

$(document).ready(function () {

    // Set activate link in navbar
    let navLinks = document.querySelectorAll(".nav-link");
    let navbarBrand = document.querySelector(".navbar-brand");
    let homeLink = document.getElementById("homeLink");

    function removeActiveClass() {
        navLinks.forEach(nav => nav.classList.remove("active")); // Remove 'active' from all links
    }

    navLinks.forEach(link => {
        link.addEventListener("click", function () {

            removeActiveClass();

            this.classList.add("active"); // Add 'active' to the clicked link

            sessionStorage.setItem("activeLink", this.href); // Store active link
        });
    })
    navbarBrand.addEventListener("click", function () {
        removeActiveClass();
        sessionStorage.setItem("activeLink", homeLink.href);
    })

    //Restore active link after refresh
    let savedActive = sessionStorage.getItem("activeLink");
    if (savedActive) {
        navLinks.forEach(link => {
            if (link.href === savedActive) {
                link.classList.add("active");
            }
        });
    }
    else {
        homeLink.classList.add("active");
    }
});



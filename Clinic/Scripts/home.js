document.addEventListener("DOMContentLoaded", function () {
    var sections = document.querySelectorAll(".fade-section");
    var observer = new IntersectionObserver(function (entries) {
        entries.forEach(function (entry) {
            if (entry.isIntersecting) {
                entry.target.classList.add("visible");
            }
        });
    }, { threshold: 0.15 });
    sections.forEach(function (section) {
        observer.observe(section);
    });
});

function togglePassword() {
    var passwordField = document.getElementById("passwordField");
    var icon = document.getElementById("toggleIcon");
    if (passwordField.type === "password") {
        passwordField.type = "text";
        icon.classList.remove("fa-eye");
        icon.classList.add("fa-eye-slash");
    } else {
        passwordField.type = "password";
        icon.classList.remove("fa-eye-slash");
        icon.classList.add("fa-eye");
    }
}



function togglePassword() {
    var passwordField = document.getElementById("passwordField");
    var icon = document.getElementById("toggleIcon");
    if (passwordField.type === "password") {
        passwordField.type = "text";
        icon.classList.remove("fa-eye");
        icon.classList.add("fa-eye-slash");
    } else {
        passwordField.type = "password";
        icon.classList.remove("fa-eye-slash");
        icon.classList.add("fa-eye");
    }
}
/* =========================================================
   COMMUNITY CLINIC LOGIN
   ========================================================= */


/* =========================================================
   PASSWORD VISIBILITY
   ========================================================= */

function togglePassword() {

    var passwordField =
        document.getElementById("passwordField");

    var icon =
        document.getElementById("toggleIcon");


    if (!passwordField || !icon) {
        return;
    }


    if (passwordField.type === "password") {

        passwordField.type = "text";

        icon.classList.remove("fa-eye");

        icon.classList.add("fa-eye-slash");

    }

    else {

        passwordField.type = "password";

        icon.classList.remove("fa-eye-slash");

        icon.classList.add("fa-eye");

    }
}


/* =========================================================
   ROLE SELECTION
   ========================================================= */

function selectRole(role) {

    var tabs =
        document.querySelectorAll(".role-tab");


    tabs.forEach(function (tab) {

        tab.classList.remove("active");


        if (tab.getAttribute("data-role") === role) {

            tab.classList.add("active");

        }

    });


    var flipInner =
        document.getElementById("flipCardInner");

    var roleInput =
        document.getElementById("roleInput");

    var roleTitle =
        document.getElementById("roleTitle");

    var roleSubtitle =
        document.getElementById("roleSubtitle");

    var roleButtonText =
        document.getElementById("roleButtonText");

    var roleIcon =
        document.getElementById("roleIcon");


    if (!flipInner) {
        return;
    }


    if (roleInput &&
        roleInput.value === role) {

        return;

    }


    /* Start animation */

    flipInner.classList.add("flipping");


    if (roleIcon) {

        roleIcon.classList.add("icon-change");

    }


    /* Change content halfway through flip */

    setTimeout(function () {


        if (roleInput) {

            roleInput.value = role;

        }


        if (roleButtonText) {

            roleButtonText.innerText =
                getRoleTranslation(role);

        }


        if (role === "Patient") {

            roleTitle.innerHTML =
                "<span>" +
                getText("Patient", "Isiguli") +
                "</span> " +
                getText("Login", "Ngena");


            roleSubtitle.innerText =
                getText(
                    "Access your appointments and health records",
                    "Finyelela kuma-aphoyintimenti akho namarekhodi ezempilo"
                );


            roleIcon.innerHTML =
                '<i class="fa-solid fa-user"></i>';

        }


        else if (role === "Doctor") {

            roleTitle.innerHTML =
                "<span>" +
                getText("Doctor", "Udokotela") +
                "</span> " +
                getText("Login", "Ngena");


            roleSubtitle.innerText =
                getText(
                    "Manage your schedule and patient notes",
                    "Phatha uhlelo lwakho kanye namanothi eziguli"
                );


            roleIcon.innerHTML =
                '<i class="fa-solid fa-user-doctor"></i>';

        }


        else if (role === "Admin") {

            roleTitle.innerHTML =
                "<span>" +
                getText("Admin", "Umphathi") +
                "</span> " +
                getText("Login", "Ngena");


            roleSubtitle.innerText =
                getText(
                    "Manage bookings and clinic operations",
                    "Phatha ukubhukha kanye nokusebenza komtholampilo"
                );


            roleIcon.innerHTML =
                '<i class="fa-solid fa-shield-halved"></i>';

        }


        if (roleIcon) {

            roleIcon.classList.remove("icon-change");

        }


        flipInner.classList.remove("flipping");


    }, 350);

}


/* =========================================================
   LANGUAGE SYSTEM
   ========================================================= */


/*
    Returns the correct translation.
*/

function getText(english, zulu) {

    var language =
        localStorage.getItem("clinicLanguage") || "en";


    if (language === "zu") {

        return zulu;

    }


    return english;

}


/*
    Translate role name.
*/

function getRoleTranslation(role) {

    if (role === "Patient") {

        return getText(
            "Patient",
            "Isiguli"
        );

    }


    if (role === "Doctor") {

        return getText(
            "Doctor",
            "Udokotela"
        );

    }


    if (role === "Admin") {

        return getText(
            "Admin",
            "Umphathi"
        );

    }


    return role;

}


/* =========================================================
   LANGUAGE MENU
   ========================================================= */

function toggleLanguageMenu() {

    var selector =
        document.querySelector(".language-selector");


    if (!selector) {
        return;
    }


    selector.classList.toggle("open");

}


/* =========================================================
   CHANGE LANGUAGE
   ========================================================= */

function changeLanguage(language) {

    localStorage.setItem(
        "clinicLanguage",
        language
    );


    applyLanguage(language);


    var selector =
        document.querySelector(".language-selector");


    if (selector) {

        selector.classList.remove("open");

    }

}


/* =========================================================
   APPLY LANGUAGE
   ========================================================= */

function applyLanguage(language) {

    var elements =
        document.querySelectorAll("[data-en][data-zu]");


    elements.forEach(function (element) {

        if (language === "zu") {

            element.innerText =
                element.getAttribute("data-zu");

        }

        else {

            element.innerText =
                element.getAttribute("data-en");

        }

    });


    /* Language button */

    var currentLanguage =
        document.getElementById("currentLanguage");


    if (currentLanguage) {

        currentLanguage.innerText =
            language === "zu"
                ? "isiZulu"
                : "English";

    }


    /* Email placeholder */

    var email =
        document.getElementById("Email");


    if (email) {

        email.placeholder =
            language === "zu"
                ? "Faka i-imeyili yakho"
                : "Enter your email";

    }


    /* Password placeholder */

    var password =
        document.getElementById("passwordField");


    if (password) {

        password.placeholder =
            language === "zu"
                ? "Faka iphasiwedi yakho"
                : "Enter your password";

    }


    /* Active language */

    var englishOption =
        document.getElementById("englishOption");

    var zuluOption =
        document.getElementById("zuluOption");


    if (englishOption) {

        englishOption.classList.toggle(
            "active",
            language === "en"
        );

    }


    if (zuluOption) {

        zuluOption.classList.toggle(
            "active",
            language === "zu"
        );

    }


    /*
       Update role-specific text because it isn't
       stored in data attributes.
    */

    var roleInput =
        document.getElementById("roleInput");


    if (roleInput) {

        updateRoleLanguage(
            roleInput.value,
            language
        );

    }

}


/* =========================================================
   UPDATE ROLE TEXT AFTER LANGUAGE CHANGE
   ========================================================= */

function updateRoleLanguage(role, language) {

    var roleTitle =
        document.getElementById("roleTitle");

    var roleSubtitle =
        document.getElementById("roleSubtitle");

    var roleButtonText =
        document.getElementById("roleButtonText");


    if (!roleTitle ||
        !roleSubtitle ||
        !roleButtonText) {

        return;

    }


    var loginText =
        language === "zu"
            ? "Ngena"
            : "Login";


    if (role === "Patient") {

        roleTitle.innerHTML =
            "<span>" +
            (language === "zu"
                ? "Isiguli"
                : "Patient") +
            "</span> " +
            loginText;


        roleSubtitle.innerText =
            language === "zu"
                ? "Finyelela kuma-aphoyintimenti akho namarekhodi ezempilo"
                : "Access your appointments and health records";


        roleButtonText.innerText =
            language === "zu"
                ? "Isiguli"
                : "Patient";

    }


    else if (role === "Doctor") {

        roleTitle.innerHTML =
            "<span>" +
            (language === "zu"
                ? "Udokotela"
                : "Doctor") +
            "</span> " +
            loginText;


        roleSubtitle.innerText =
            language === "zu"
                ? "Phatha uhlelo lwakho kanye namanothi eziguli"
                : "Manage your schedule and patient notes";


        roleButtonText.innerText =
            language === "zu"
                ? "Udokotela"
                : "Doctor";

    }


    else if (role === "Admin") {

        roleTitle.innerHTML =
            "<span>" +
            (language === "zu"
                ? "Umphathi"
                : "Admin") +
            "</span> " +
            loginText;


        roleSubtitle.innerText =
            language === "zu"
                ? "Phatha ukubhukha kanye nokusebenza komtholampilo"
                : "Manage bookings and clinic operations";


        roleButtonText.innerText =
            language === "zu"
                ? "Umphathi"
                : "Admin";

    }

}


/* =========================================================
   INITIALIZE LANGUAGE
   ========================================================= */

document.addEventListener(
    "DOMContentLoaded",
    function () {


        var savedLanguage =
            localStorage.getItem("clinicLanguage");


        if (!savedLanguage) {

            savedLanguage = "en";

            localStorage.setItem(
                "clinicLanguage",
                "en"
            );

        }


        applyLanguage(savedLanguage);


    }
);


/* =========================================================
   CLOSE LANGUAGE MENU WHEN CLICKING OUTSIDE
   ========================================================= */

document.addEventListener(
    "click",
    function (event) {


        var selector =
            document.querySelector(".language-selector");


        if (!selector) {
            return;
        }


        if (!selector.contains(event.target)) {

            selector.classList.remove("open");

        }

    }
);
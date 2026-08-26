document.addEventListener("DOMContentLoaded", function () {

    /* DOCTOR CARD SELECTION (Book page) */
    var doctorCards = document.querySelectorAll(".doctor-card");

    doctorCards.forEach(function (card) {
        var radio = card.querySelector(".doctor-radio");

        card.addEventListener("click", function () {
            doctorCards.forEach(function (c) { c.classList.remove("selected"); });
            card.classList.add("selected");
            radio.checked = true;
        });
    });

    /* TIME SLOT SELECTION (Book page) */
    var slotItems = document.querySelectorAll(".slot-item:not(.slot-taken)");

    slotItems.forEach(function (item) {
        var radio = item.querySelector(".slot-radio");

        item.addEventListener("click", function () {
            slotItems.forEach(function (s) { s.classList.remove("selected"); });
            item.classList.add("selected");
            radio.checked = true;
        });
    });

    /* PRIORITY SELECTION (Book page) */
    var priorityCards = document.querySelectorAll(".priority-card");

    priorityCards.forEach(function (card) {
        var radio = card.querySelector(".priority-radio");

        if (radio.checked) {
            card.classList.add("selected");
        }

        card.addEventListener("click", function () {
            priorityCards.forEach(function (c) { c.classList.remove("selected"); });
            card.classList.add("selected");
            radio.checked = true;
        });
    });

    /* APPOINTMENT TABS (My Appointments page) */
    var tabs = document.querySelectorAll(".appt-tab");

    tabs.forEach(function (tab) {
        tab.addEventListener("click", function () {
            tabs.forEach(function (t) { t.classList.remove("active"); });
            tab.classList.add("active");

            var target = tab.getAttribute("data-tab");

            document.querySelectorAll(".appt-panel").forEach(function (panel) {
                panel.style.display = "none";
            });

            var activePanel = document.getElementById("panel-" + target);
            if (activePanel) {
                activePanel.style.display = "block";
            }
        });
    });

    /* CANCEL CONFIRMATION MODAL */
    var cancelModal = document.getElementById("cancelModal");
    var cancelTriggers = document.querySelectorAll(".cancel-trigger");
    var cancelClose = document.getElementById("cancelModalClose");
    var cancelIdInput = document.getElementById("cancelAppointmentId");
    var cancelModalText = document.getElementById("cancelModalText");

    cancelTriggers.forEach(function (btn) {
        btn.addEventListener("click", function () {
            var id = btn.getAttribute("data-id");
            var doctor = btn.getAttribute("data-doctor");

            if (cancelIdInput) cancelIdInput.value = id;
            if (cancelModalText) {
                cancelModalText.innerText =
                    "This will cancel your appointment with " + doctor + ". This action cannot be undone.";
            }

            if (cancelModal) cancelModal.classList.add("open");
        });
    });

    if (cancelClose) {
        cancelClose.addEventListener("click", function () {
            cancelModal.classList.remove("open");
        });
    }

    if (cancelModal) {
        cancelModal.addEventListener("click", function (e) {
            if (e.target === cancelModal) {
                cancelModal.classList.remove("open");
            }
        });
    }

});
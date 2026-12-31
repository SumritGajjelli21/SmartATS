// SmartATS Phase 1 client-side interactions
(function () {
    "use strict";

    function renderSkillChips(container, rawList, cssClass, emptyLabel) {
        if (!container) return;
        container.textContent = "";

        var items = (rawList || "")
            .split("|")
            .map(function (s) { return s.trim(); })
            .filter(Boolean);

        if (items.length === 0) {
            var emptySpan = document.createElement("span");
            emptySpan.className = "small text-muted";
            emptySpan.textContent = emptyLabel;
            container.appendChild(emptySpan);
            return;
        }

        items.forEach(function (skill) {
            var chip = document.createElement("span");
            chip.className = "skill-chip " + cssClass;
            chip.textContent = skill;
            container.appendChild(chip);
        });
    }

    function applyStatusClass(badgeEl, statusText) {
        if (!badgeEl) return;
        badgeEl.className = "badge status-badge";
        switch (statusText) {
            case "Shortlisted":
                badgeEl.classList.add("status-shortlisted");
                break;
            case "Interview":
                badgeEl.classList.add("status-interview");
                break;
            case "In Review":
                badgeEl.classList.add("status-review");
                break;
            default:
                badgeEl.classList.add("status-new");
                break;
        }
    }

    document.addEventListener("DOMContentLoaded", function () {
        // Hydrate shared Upcoming Phase Modal
        var upcomingModal = document.getElementById("upcomingPhaseModal");
        if (upcomingModal) {
            upcomingModal.addEventListener("show.bs.modal", function (event) {
                var trigger = event.relatedTarget;
                if (!trigger) return;
                var titleEl = document.getElementById("upcomingPhaseModalTitle");
                var descEl = document.getElementById("upcomingPhaseModalDesc");
                if (titleEl) titleEl.textContent = trigger.getAttribute("data-phase-title") || "Upcoming Module";
                if (descEl) descEl.textContent = trigger.getAttribute("data-phase-desc") || "";
            });
        }

        // Hydrate Candidate Detail Modal on Dashboard
        var candidateModal = document.getElementById("candidateDetailModal");
        if (candidateModal) {
            candidateModal.addEventListener("show.bs.modal", function (event) {
                var btn = event.relatedTarget;
                if (!btn) return;

                var setText = function (id, value) {
                    var el = document.getElementById(id);
                    if (el) el.textContent = value || "";
                };

                var avatar = document.getElementById("modalCandidateAvatar");
                if (avatar) {
                    avatar.textContent = btn.getAttribute("data-initials") || "NA";
                    avatar.style.background = btn.getAttribute("data-color") || "#4f46e5";
                }

                setText("modalCandidateName", btn.getAttribute("data-name"));
                setText("modalCandidateRole", btn.getAttribute("data-role"));
                setText("modalCandidateEmail", btn.getAttribute("data-email"));
                setText("modalCandidateLocation", btn.getAttribute("data-location"));
                setText("modalCandidateExperience", btn.getAttribute("data-experience"));
                setText("modalCandidateEducation", btn.getAttribute("data-education"));
                setText("modalCandidateResume", btn.getAttribute("data-resume"));
                setText("modalCandidateSummary", btn.getAttribute("data-summary"));
                setText("modalCandidateScore", (btn.getAttribute("data-score") || "0") + "%");

                var statusText = btn.getAttribute("data-status") || "New";
                var statusBadge = document.getElementById("modalCandidateStatus");
                if (statusBadge) {
                    statusBadge.textContent = statusText;
                    applyStatusClass(statusBadge, statusText);
                }

                renderSkillChips(
                    document.getElementById("modalMatchedSkills"),
                    btn.getAttribute("data-matched"),
                    "skill-matched",
                    "No matched skills recorded"
                );
                renderSkillChips(
                    document.getElementById("modalMissingSkills"),
                    btn.getAttribute("data-missing"),
                    "skill-missing",
                    "No skill gaps detected"
                );
            });
        }

        // Dashboard Table Filtering
        var searchInput = document.getElementById("candidateSearch");
        var statusFilter = document.getElementById("statusFilter");
        var roleFilter = document.getElementById("roleFilter");
        var table = document.getElementById("candidatesTable");
        var emptyState = document.getElementById("emptyFilterState");

        function filterDashboardTable() {
            if (!table) return;
            var query = (searchInput && searchInput.value ? searchInput.value : "").trim().toLowerCase();
            var status = statusFilter ? statusFilter.value : "";
            var role = roleFilter ? roleFilter.value : "";
            var rows = table.querySelectorAll("tbody tr");
            var visibleCount = 0;

            rows.forEach(function (row) {
                var blob = row.getAttribute("data-search") || "";
                var rowStatus = row.getAttribute("data-status") || "";
                var rowRole = row.getAttribute("data-role") || "";

                var matchesQuery = !query || blob.indexOf(query) !== -1;
                var matchesStatus = !status || rowStatus === status;
                var matchesRole = !role || rowRole === role;

                if (matchesQuery && matchesStatus && matchesRole) {
                    row.classList.remove("d-none");
                    visibleCount++;
                } else {
                    row.classList.add("d-none");
                }
            });

            if (emptyState) {
                emptyState.classList.toggle("d-none", visibleCount > 0);
            }
        }

        if (searchInput) searchInput.addEventListener("input", filterDashboardTable);
        if (statusFilter) statusFilter.addEventListener("change", filterDashboardTable);
        if (roleFilter) roleFilter.addEventListener("change", filterDashboardTable);

        // Candidates Directory Card Filtering
        var cardSearch = document.getElementById("candidateCardSearch");
        var cardStatus = document.getElementById("candidateCardStatus");
        var cardGrid = document.getElementById("candidateCardsGrid");
        var cardEmpty = document.getElementById("candidateCardsEmpty");

        function filterCandidateCards() {
            if (!cardGrid) return;
            var query = (cardSearch && cardSearch.value ? cardSearch.value : "").trim().toLowerCase();
            var status = cardStatus ? cardStatus.value : "";
            var cols = cardGrid.querySelectorAll(".candidate-card-col");
            var visibleCount = 0;

            cols.forEach(function (col) {
                var blob = col.getAttribute("data-search") || "";
                var colStatus = col.getAttribute("data-status") || "";

                var show = (!query || blob.indexOf(query) !== -1) && (!status || colStatus === status);
                col.classList.toggle("d-none", !show);
                if (show) visibleCount++;
            });

            if (cardEmpty) {
                cardEmpty.classList.toggle("d-none", visibleCount > 0);
            }
        }

        if (cardSearch) cardSearch.addEventListener("input", filterCandidateCards);
        if (cardStatus) cardStatus.addEventListener("change", filterCandidateCards);
    });
})();

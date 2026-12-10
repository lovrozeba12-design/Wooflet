// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

document.addEventListener("DOMContentLoaded", () => {
    const welcome = document.getElementById("welcome-screen");
    const throwBall = document.getElementById("throw-ball");
    const skipIntro = document.getElementById("skip-intro");
    const introHint = document.getElementById("intro-hint");
    const reduceMotion = window.matchMedia("(prefers-reduced-motion: reduce)");

    if (welcome && throwBall && skipIntro && !sessionStorage.getItem("wooflet-welcome-seen")) {
        welcome.showModal();
        throwBall.focus();

        const dismissWelcome = () => {
            sessionStorage.setItem("wooflet-welcome-seen", "true");
            document.documentElement.classList.remove("show-welcome");
            welcome.close();
        };

        throwBall.addEventListener("click", () => {
            if (reduceMotion.matches) {
                dismissWelcome();
                return;
            }

            welcome.classList.add("ball-thrown");
            throwBall.disabled = true;
            skipIntro.disabled = true;
            introHint.textContent = "Nice throw! Let the good walks begin.";
            window.setTimeout(dismissWelcome, 850);
        });

        skipIntro.addEventListener("click", dismissWelcome);
        welcome.addEventListener("cancel", () => {
            sessionStorage.setItem("wooflet-welcome-seen", "true");
            document.documentElement.classList.remove("show-welcome");
        });
    } else {
        document.documentElement.classList.remove("show-welcome");
    }

    const menuToggle = document.querySelector(".menu-toggle");
    const navigation = document.getElementById("primary-navigation");
    if (menuToggle && navigation) {
        menuToggle.addEventListener("click", () => {
            const isOpen = menuToggle.getAttribute("aria-expanded") === "true";
            menuToggle.setAttribute("aria-expanded", String(!isOpen));
            menuToggle.setAttribute("aria-label", isOpen ? "Open navigation" : "Close navigation");
            navigation.classList.toggle("is-open", !isOpen);
        });

        navigation.querySelectorAll("a").forEach((link) => {
            link.addEventListener("click", () => {
                menuToggle.setAttribute("aria-expanded", "false");
                menuToggle.setAttribute("aria-label", "Open navigation");
                navigation.classList.remove("is-open");
            });
        });
    }

    const servicesTrack = document.querySelector("[data-services-track]");
    if (servicesTrack) {
        const slides = Array.from(servicesTrack.querySelectorAll(".service-card"));
        const status = document.querySelector("[data-service-status]");
        const previous = document.querySelector("[data-service-previous]");
        const next = document.querySelector("[data-service-next]");
        let currentService = 0;

        const updateServiceStatus = () => {
            const firstSlide = slides[0];
            const gap = Number.parseFloat(window.getComputedStyle(servicesTrack).columnGap) || 0;
            currentService = firstSlide
                ? Math.max(0, Math.min(slides.length - 1, Math.round(servicesTrack.scrollLeft / (firstSlide.getBoundingClientRect().width + gap))))
                : 0;

            if (status) {
                status.textContent = `Showing service ${currentService + 1} of ${slides.length}`;
            }
        };

        const moveService = (direction) => {
            currentService = Math.max(0, Math.min(slides.length - 1, currentService + direction));
            slides[currentService].scrollIntoView({
                behavior: reduceMotion.matches ? "auto" : "smooth",
                block: "nearest",
                inline: "start"
            });
            updateServiceStatus();
        };

        previous?.addEventListener("click", () => moveService(-1));
        next?.addEventListener("click", () => moveService(1));
        servicesTrack.addEventListener("scroll", updateServiceStatus, { passive: true });
        window.addEventListener("resize", updateServiceStatus);
        updateServiceStatus();
    }

    const steps = document.querySelectorAll("[data-step]");
    if (steps.length && "IntersectionObserver" in window) {
        const stepObserver = new IntersectionObserver((entries) => {
            entries.forEach((entry) => {
                if (entry.isIntersecting) {
                    steps.forEach((step) => step.classList.toggle("is-active", step === entry.target));
                }
            });
        }, { rootMargin: "-38% 0px -38% 0px", threshold: 0 });

        steps.forEach((step) => stepObserver.observe(step));
    }

    const stories = [
        {
            quote: "“Milo comes home happily tired and promptly falls asleep in the sunbeam. His new favorite part of the day is no contest.”",
            name: "Jamie & Milo",
            detail: "Walks together · Sample story",
            avatar: "M"
        },
        {
            quote: "“Poppy's sitter kept her routine just right. We came home to a relaxed pup and the sweetest little photo update.”",
            name: "Alex & Poppy",
            detail: "Pet sitting · Sample story",
            avatar: "P"
        },
        {
            quote: "“A quick midday visit turned into the highlight of the week. Bean has a new friend on the block.”",
            name: "Riley & Bean",
            detail: "Drop-in visits · Sample story",
            avatar: "B"
        }
    ];
    const quote = document.querySelector("[data-story-quote]");
    const name = document.querySelector("[data-story-name]");
    const detail = document.querySelector("[data-story-detail]");
    const avatar = document.querySelector("[data-story-avatar]");
    const count = document.querySelector("[data-story-count]");
    let currentStory = 0;

    const showStory = (direction) => {
        currentStory = (currentStory + direction + stories.length) % stories.length;
        const story = stories[currentStory];
        if (quote && name && detail && avatar && count) {
            quote.textContent = story.quote;
            name.textContent = story.name;
            detail.textContent = story.detail;
            avatar.textContent = story.avatar;
            count.innerHTML = `${String(currentStory + 1).padStart(2, "0")} <span>/ ${String(stories.length).padStart(2, "0")}</span>`;
        }
    };

    document.querySelector("[data-story-previous]")?.addEventListener("click", () => showStory(-1));
    document.querySelector("[data-story-next]")?.addEventListener("click", () => showStory(1));
});

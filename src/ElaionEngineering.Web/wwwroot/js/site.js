/**
 * Elaion Engineering - Corporate Interactivity & Animations
 * Inspired by Petrofossil Engineering Aesthetic: Smooth scroll reveals,
 * live animated KPI counters, interactive plant filter tabs, and fluid process flow.
 */

document.addEventListener('DOMContentLoaded', function () {
    initNavbarScroll();
    initSmoothScrollAndActiveNav();
    initScrollRevealAnimations();
    initKpiCounters();
    initPlantCategoryFilter();
    initContactFormAjax();
    initPlantRfqAutoSelect();
});

/**
 * Navbar background transition on scroll
 */
function initNavbarScroll() {
    const navbar = document.querySelector('.site-navbar');
    if (!navbar) return;

    const handleScroll = () => {
        if (window.scrollY > 30) {
            navbar.classList.add('scrolled');
        } else {
            navbar.classList.remove('scrolled');
        }
    };

    window.addEventListener('scroll', handleScroll, { passive: true });
    handleScroll();
}

/**
 * Smooth scrolling and dynamic active link highlighting
 */
function initSmoothScrollAndActiveNav() {
    const navLinks = document.querySelectorAll('.site-navbar .nav-link[href^="#"]');
    const sections = Array.from(navLinks)
        .map(link => {
            const targetId = link.getAttribute('href');
            if (targetId && targetId !== '#') {
                return document.querySelector(targetId);
            }
            return null;
        })
        .filter(el => el !== null);

    // Close mobile collapse on link click
    const navbarCollapse = document.getElementById('navbarResponsive');
    navLinks.forEach(link => {
        link.addEventListener('click', () => {
            if (navbarCollapse && navbarCollapse.classList.contains('show')) {
                const bsCollapse = bootstrap.Collapse.getInstance(navbarCollapse);
                if (bsCollapse) {
                    bsCollapse.hide();
                }
            }
        });
    });

    // Active state highlighting on scroll
    const updateActiveNav = () => {
        const scrollPosition = window.scrollY + 140;

        sections.forEach(section => {
            const top = section.offsetTop;
            const height = section.offsetHeight;
            const id = section.getAttribute('id');

            if (scrollPosition >= top && scrollPosition < top + height) {
                navLinks.forEach(link => {
                    link.classList.remove('active');
                    if (link.getAttribute('href') === `#${id}`) {
                        link.classList.add('active');
                    }
                });
            }
        });
    };

    window.addEventListener('scroll', updateActiveNav, { passive: true });
    updateActiveNav();
}

/**
 * Scroll Reveal Animations (Petrofossil referral)
 * Uses native IntersectionObserver for high 60fps performance
 */
function initScrollRevealAnimations() {
    const revealElements = document.querySelectorAll('.reveal, .reveal-up, .reveal-left, .reveal-right, .reveal-fade');
    if (!revealElements.length) return;

    const observerOptions = {
        threshold: 0.15,
        rootMargin: '0px 0px -40px 0px'
    };

    const revealObserver = new IntersectionObserver((entries, observer) => {
        entries.forEach(entry => {
            if (entry.isIntersecting) {
                entry.target.classList.add('active');
                observer.unobserve(entry.target);
            }
        });
    }, observerOptions);

    revealElements.forEach(el => revealObserver.observe(el));
}

/**
 * Live KPI Counter Animation
 * Counts up numbers smoothly when visible in viewport
 */
function initKpiCounters() {
    const counterElements = document.querySelectorAll('[data-counter-target]');
    if (!counterElements.length) return;

    const counterObserver = new IntersectionObserver((entries, observer) => {
        entries.forEach(entry => {
            if (entry.isIntersecting) {
                animateCounter(entry.target);
                observer.unobserve(entry.target);
            }
        });
    }, { threshold: 0.3 });

    counterElements.forEach(el => counterObserver.observe(el));

    function animateCounter(el) {
        const target = parseFloat(el.getAttribute('data-counter-target')) || 0;
        const prefix = el.getAttribute('data-counter-prefix') || '';
        const suffix = el.getAttribute('data-counter-suffix') || '';
        const duration = parseInt(el.getAttribute('data-counter-duration')) || 1600;
        const startTime = performance.now();

        function update(now) {
            const elapsed = now - startTime;
            const progress = Math.min(elapsed / duration, 1);
            // Ease-out cubic formula
            const easeOutProgress = 1 - Math.pow(1 - progress, 3);
            const current = Math.floor(easeOutProgress * target);

            el.textContent = `${prefix}${current}${suffix}`;

            if (progress < 1) {
                requestAnimationFrame(update);
            } else {
                el.textContent = `${prefix}${target}${suffix}`;
            }
        }

        requestAnimationFrame(update);
    }
}

/**
 * Interactive Plant Category Filter (Petrofossil tabbed design)
 */
function initPlantCategoryFilter() {
    const filterButtons = document.querySelectorAll('.plant-filter-tab');
    const plantCards = document.querySelectorAll('.plant-card-col');

    if (!filterButtons.length || !plantCards.length) return;

    filterButtons.forEach(btn => {
        btn.addEventListener('click', function () {
            // Update active tab state
            filterButtons.forEach(b => b.classList.remove('active'));
            this.classList.add('active');

            const filterValue = this.getAttribute('data-filter') || 'all';

            plantCards.forEach(card => {
                const category = card.getAttribute('data-category') || '';
                if (filterValue === 'all' || category.toLowerCase().includes(filterValue.toLowerCase())) {
                    card.style.display = '';
                    setTimeout(() => {
                        card.style.opacity = '1';
                        card.style.transform = 'translateY(0) scale(1)';
                    }, 50);
                } else {
                    card.style.opacity = '0';
                    card.style.transform = 'translateY(15px) scale(0.96)';
                    setTimeout(() => {
                        card.style.display = 'none';
                    }, 250);
                }
            });
        });
    });
}

/**
 * Pre-selects plant technology in the RFQ dropdown when clicking plant card action
 */
function initPlantRfqAutoSelect() {
    document.querySelectorAll('[data-service-select]').forEach(btn => {
        btn.addEventListener('click', function (e) {
            const serviceName = this.getAttribute('data-service-select');
            const selectEl = document.getElementById('selectIndustryOrService');
            if (selectEl && serviceName) {
                for (let i = 0; i < selectEl.options.length; i++) {
                    const opt = selectEl.options[i];
                    if (opt.text.toLowerCase().includes(serviceName.toLowerCase()) ||
                        opt.value.toLowerCase().includes(serviceName.toLowerCase())) {
                        selectEl.selectedIndex = i;
                        break;
                    }
                }
                // Highlight the select element briefly
                selectEl.classList.add('highlight-glow');
                setTimeout(() => selectEl.classList.remove('highlight-glow'), 1800);
            }
        });
    });
}

/**
 * Handles contact form submission asynchronously with graceful feedback and fallbacks
 */
function initContactFormAjax() {
    const form = document.getElementById('corporateContactForm');
    const submitBtn = document.getElementById('btnSubmitContact');
    const btnText = document.getElementById('btnSubmitText');
    const btnSpinner = document.getElementById('btnSubmitSpinner');
    const feedbackContainer = document.getElementById('formFeedbackAlert');

    if (!form || !submitBtn) return;

    form.addEventListener('submit', async function (event) {
        event.preventDefault();

        // Check jQuery validation if loaded
        if (window.jQuery && typeof jQuery(form).valid === 'function') {
            if (!jQuery(form).valid()) {
                return;
            }
        } else if (!form.checkValidity()) {
            form.reportValidity();
            return;
        }

        // Set loading state
        submitBtn.disabled = true;
        if (btnSpinner) btnSpinner.classList.remove('d-none');
        if (btnText) btnText.textContent = 'Submitting Technical RFQ...';
        if (feedbackContainer) {
            feedbackContainer.innerHTML = '';
            feedbackContainer.classList.add('d-none');
        }

        try {
            const formData = new FormData(form);

            const response = await fetch(form.action, {
                method: 'POST',
                body: formData,
                headers: {
                    'X-Requested-With': 'XMLHttpRequest',
                    'Accept': 'application/json'
                }
            });

            const data = await response.json();

            if (data.success) {
                showFeedback(
                    feedbackContainer,
                    'success',
                    data.message || 'Thank you. Your project enquiry has been received.'
                );
                form.reset();
            } else {
                let errorHtml = `<strong>Notice:</strong> ${data.message || 'Unable to submit enquiry at this time.'}`;

                if (data.errors && data.errors.length > 0) {
                    errorHtml += '<ul class="mt-2 mb-1 ps-3">';
                    data.errors.forEach(err => {
                        errorHtml += `<li>${err}</li>`;
                    });
                    errorHtml += '</ul>';
                }

                if (data.fallbackUrl) {
                    errorHtml += `<div class="mt-3">
                        <a href="${data.fallbackUrl}" target="_blank" rel="noopener noreferrer" class="btn btn-sm btn-outline-light">
                            Open Google Form Directly &rarr;
                        </a>
                    </div>`;
                }

                showFeedback(feedbackContainer, 'error', errorHtml);
            }
        } catch (error) {
            console.error('Contact form submission error:', error);
            showFeedback(
                feedbackContainer,
                'error',
                'A network communication issue occurred while submitting the form. Please contact us directly at <a href="mailto:contact@elaionengineering.com" class="text-decoration-underline text-white">contact@elaionengineering.com</a>.'
            );
        } finally {
            // Restore button state
            submitBtn.disabled = false;
            if (btnSpinner) btnSpinner.classList.add('d-none');
            if (btnText) btnText.textContent = 'Submit Technical RFQ';
        }
    });
}

function showFeedback(container, type, messageHtml) {
    if (!container) return;

    container.className = `feedback-alert feedback-alert-${type === 'success' ? 'success' : 'error'} mb-4`;
    container.innerHTML = `
        <div class="feedback-icon me-2">
            ${type === 'success'
                ? '<svg width="22" height="22" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M22 11.08V12a10 10 0 1 1-5.93-9.14"></path><polyline points="22 4 12 14.01 9 11.01"></polyline></svg>'
                : '<svg width="22" height="22" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="12" r="10"></circle><line x1="12" y1="8" x2="12"></line><line x1="12" y1="16" x2="12.01" y2="16"></line></svg>'
            }
        </div>
        <div class="feedback-content flex-grow-1">${messageHtml}</div>
    `;
    container.classList.remove('d-none');
    container.scrollIntoView({ behavior: 'smooth', block: 'nearest' });
}

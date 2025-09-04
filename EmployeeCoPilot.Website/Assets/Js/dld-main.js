

// class DldCalendar {
//     constructor() {
//         this.currentDate = new Date();
//         this.selectedDate = null;
//         this.today = new Date();

//         // Sample events data - you can modify this
//         this.events = {
//             '2025-06-10': true,
//             '2025-06-17': true,
//             '2025-06-19': true,
//             '2025-06-25': true,
//             '1999-06-17': true
//         };

//         this.monthNames = [
//             'January', 'February', 'March', 'April', 'May', 'June',
//             'July', 'August', 'September', 'October', 'November', 'December'
//         ];

//         this.init();
//     }

//     init() {
//         this.bindEvents();
//         this.render();
//     }

//     bindEvents() {
//         console.log("Binding Events")
//         const prevMonthBtn = document.getElementById('prevMonth');
//         if (prevMonthBtn) {
//             console.log("Exist ");

//         } else {
//             console.log("Not exist");

//         }
//         prevMonthBtn.addEventListener('click', () => {
//             this.currentDate.setMonth(this.currentDate.getMonth() - 1);
//             this.render();
//         });

//         const nextMonthBtn = document.getElementById('nextMonth');
//         nextMonthBtn.addEventListener('click', () => {
//             this.currentDate.setMonth(this.currentDate.getMonth() + 1);
//             this.render();
//         });
//     }

//     render() {
//         this.renderHeader();
//         this.renderDates();
//     }

//     renderHeader() {
//         const monthYear = document.getElementById('monthYear');
//         monthYear.textContent = `${this.monthNames[this.currentDate.getMonth()]}, ${this.currentDate.getFullYear()}`;
//     }

//     renderDates() {
//         const datesContainer = document.getElementById('calendarDates');
//         datesContainer.innerHTML = '';

//         const year = this.currentDate.getFullYear();
//         const month = this.currentDate.getMonth();

//         // First day of the month
//         const firstDay = new Date(year, month, 1);
//         const lastDay = new Date(year, month + 1, 0);

//         // Start from the first Sunday of the calendar view
//         const startDate = new Date(firstDay);
//         startDate.setDate(startDate.getDate() - firstDay.getDay());

//         // Generate 42 days (6 weeks)
//         for (let i = 0; i < 42; i++) {
//             const date = new Date(startDate);
//             date.setDate(startDate.getDate() + i);

//             const dateElement = this.createDateElement(date, month);
//             datesContainer.appendChild(dateElement);
//         }
//     }

//     createDateElement(date, currentMonth) {
//         const dateElement = document.createElement('div');
//         dateElement.className = 'dld-cal-date';

//         const dateNumber = document.createElement('div');
//         dateNumber.className = 'dld-cal-date-number';
//         dateNumber.textContent = date.getDate();
//         dateElement.appendChild(dateNumber);

//         // Check if date is in current month
//         if (date.getMonth() !== currentMonth) {
//             dateElement.classList.add('dld-cal-other-month');
//         }

//         // Check if date is today
//         if (this.isSameDate(date, this.today)) {
//             dateElement.classList.add('dld-cal-today');
//         }

//         // Check if date is selected
//         if (this.selectedDate && this.isSameDate(date, this.selectedDate)) {
//             dateElement.classList.add('dld-cal-selected');
//         }

//         // Check if date has events
//         const dateKey = this.formatDateKey(date);
//         if (this.events[dateKey]) {
//             dateElement.classList.add('dld-cal-has-event');
//         }

//         // Add click event
//         dateElement.addEventListener('click', () => {
//             this.selectDate(date);
//         });

//         return dateElement;
//     }

//     selectDate(date) {
//         this.selectedDate = new Date(date);
//         this.render();

//         // You can add custom logic here for when a date is selected
//         console.log('Selected date:', this.formatDate(date));
//     }

//     isSameDate(date1, date2) {
//         return date1.getFullYear() === date2.getFullYear() &&
//             date1.getMonth() === date2.getMonth() &&
//             date1.getDate() === date2.getDate();
//     }

//     formatDateKey(date) {
//         const year = date.getFullYear();
//         const month = String(date.getMonth() + 1).padStart(2, '0');
//         const day = String(date.getDate()).padStart(2, '0');
//         return `${year}-${month}-${day}`;
//     }

//     formatDate(date) {
//         return date.toLocaleDateString();
//     }

//     // Public methods to add/remove events
//     addEvent(dateString) {
//         this.events[dateString] = true;
//         this.render();
//     }

//     removeEvent(dateString) {
//         delete this.events[dateString];
//         this.render();
//     }

//     goToDate(year, month) {
//         this.currentDate = new Date(year, month - 1, 1);
//         this.render();
//     }
// }

// Initialize calendar when DOM is loaded
document.addEventListener('DOMContentLoaded', function () {
    console.log("=================================DLD MAIN JS LOADED=================================");



    // Delay the execution by 1 second (1000 milliseconds)
    setTimeout(function () {
        const prevMonthBtn = document.getElementById('prevMonth');
        const nextMonthBtn = document.getElementById('nextMonth');

        if (prevMonthBtn) {
            console.log('prevMonth button exists:', prevMonthBtn);
        } else {
            console.log('prevMonth button NOT FOUND');
        }

        if (nextMonthBtn) {
            console.log('nextMonth button exists:', nextMonthBtn);
        } else {
            console.log('nextMonth button NOT FOUND');
        }


        // window.calendar = new DldCalendar();

        document.querySelectorAll('.news-tab-wrapper').forEach(wrapper => {
            const tabs = wrapper.querySelectorAll('.tab');
            const contents = wrapper.querySelectorAll('.tab-content');

            tabs.forEach(tab => {
                tab.addEventListener('click', () => {
                    const target = tab.getAttribute('data-tab');

                    tabs.forEach(t => t.classList.remove('active'));
                    tab.classList.add('active');

                    contents.forEach(c => {
                        c.classList.remove('active');
                        if (c.getAttribute('data-content') === target) {
                            c.classList.add('active');
                        }
                    });
                });
            });
        });
        //New Tabs Ends Here

        //Task Tabs Starts Here
        document.querySelectorAll('.task-tab-wrapper').forEach(wrapper => {
            const tabs = wrapper.querySelectorAll('.tab');
            const contents = wrapper.querySelectorAll('.tab-content');

            tabs.forEach(tab => {
                tab.addEventListener('click', () => {
                    const target = tab.getAttribute('data-tab');

                    tabs.forEach(t => t.classList.remove('active'));
                    tab.classList.add('active');

                    contents.forEach(c => {
                        c.classList.remove('active');
                        if (c.getAttribute('data-content') === target) {
                            c.classList.add('active');
                        }
                    });
                });
            });
        });
        //Task Tabs Ends Here

        //InspectionVisit Tabs Starts Here
        document.querySelectorAll('.inspectionVisitRequest-tab-wrapper').forEach(wrapper => {
            const tabs = wrapper.querySelectorAll('.tab');
            const contents = wrapper.querySelectorAll('.tab-content');

            tabs.forEach(tab => {
                tab.addEventListener('click', () => {
                    const target = tab.getAttribute('data-tab');

                    tabs.forEach(t => t.classList.remove('active'));
                    tab.classList.add('active');

                    contents.forEach(c => {
                        c.classList.remove('active');
                        if (c.getAttribute('data-content') === target) {
                            c.classList.add('active');
                        }
                    });
                });
            });
        });
        //InspectionVisit Ends Here




        // ApexCharts configuration
        var options = {
            series: [38.57, 25.31, 12.25, 12.24, 10.48],
            chart: {
                type: 'donut',
                height: 350
            },
            labels: ['HR', 'Finance', 'Marketing', 'Administration', 'RERA'],
            colors: ['#4a90a4', '#2c7373', '#7fb3d3', '#c5c5c5', '#1a5f5f'],
            plotOptions: {
                pie: {
                    donut: {
                        size: '70%',
                        labels: {
                            show: true,
                            name: {
                                show: true,
                                fontSize: '16px',
                                fontWeight: 600,
                                color: '#2c3e50'
                            },
                            value: {
                                show: true,
                                fontSize: '24px',
                                fontWeight: 700,
                                color: '#2c3e50',
                                formatter: function (val) {
                                    return val + '%'
                                }
                            },
                            total: {
                                show: true,
                                showAlways: true,
                                label: 'Total',
                                fontSize: '14px',
                                fontWeight: 400,
                                color: '#6c757d',
                                formatter: function (w) {
                                    return '100%'
                                }
                            }
                        }
                    }
                }
            },
            dataLabels: {
                enabled: false
            },
            legend: {
                show: false
            },
            stroke: {
                width: 2,
                colors: ['#fff']
            },
            responsive: [{
                breakpoint: 480,
                options: {
                    chart: {
                        height: 300
                    }
                }
            }]
        };

        var chart = new ApexCharts(document.querySelector("#departmentChart"), options);
        if (!chart)
            chart.render();



        let pollData = {
            options: ['Playground 1', 'Playground 2', 'Playground 3'],
            votes: [12, 12, 17],
            userVoted: false,
            userVoteIndex: -1
        };

        // Calculate total votes
        function getTotalVotes() {
            return pollData.votes.reduce((sum, votes) => sum + votes, 0);
        }

        // Calculate percentage
        function getPercentage(votes) {
            const total = getTotalVotes();
            return total > 0 ? Math.round((votes / total) * 100) : 0;
        }

    }, 500);
});


// Generate unique error ID
function generateErrorId() {
    const now = new Date();
    const year = now.getFullYear();
    const month = String(now.getMonth() + 1).padStart(2, '0');
    const day = String(now.getDate()).padStart(2, '0');
    const hour = String(now.getHours()).padStart(2, '0');
    const minute = String(now.getMinutes()).padStart(2, '0');

    // Generate random hex string
    const randomHex = Math.random().toString(16).substr(2, 12).toUpperCase();

    return `ERR-${year}${month}${day}${hour}${minute}-${randomHex}`;
}

// Copy error ID to clipboard
function copyErrorId() {
    const errorId = document.getElementById('errorId').textContent;
    const copyBtn = document.querySelector('.dld-error-copy-btn');
    const toast = document.getElementById('copyToast');

    navigator.clipboard.writeText(errorId).then(() => {
        // Update button
        copyBtn.innerHTML = '<i class="bx bx-check"></i> Copied!';
        copyBtn.classList.add('copied');

        // Show toast
        toast.classList.add('show');

        // Reset button after 2 seconds
        setTimeout(() => {
            copyBtn.innerHTML = '<i class="bx bx-copy"></i> Copy Error ID';
            copyBtn.classList.remove('copied');
        }, 2000);

        // Hide toast after 3 seconds
        setTimeout(() => {
            toast.classList.remove('show');
        }, 3000);
    }).catch(err => {
        console.error('Failed to copy: ', err);
        // Fallback for older browsers
        const textArea = document.createElement('textarea');
        textArea.value = errorId;
        document.body.appendChild(textArea);
        textArea.select();
        document.execCommand('copy');
        document.body.removeChild(textArea);

        copyBtn.innerHTML = '<i class="bx bx-check"></i> Copied!';
        copyBtn.classList.add('copied');
        toast.classList.add('show');

        setTimeout(() => {
            copyBtn.innerHTML = '<i class="bx bx-copy"></i> Copy Error ID';
            copyBtn.classList.remove('copied');
        }, 2000);

        setTimeout(() => {
            toast.classList.remove('show');
        }, 3000);
    });
}




// Add CSS for ripple animation
const style = document.createElement('style');
style.textContent = `
            @keyframes ripple {
                to {
                    transform: scale(4);
                    opacity: 0;
                }
            }
        `;
document.head.appendChild(style);
//Copy Error ID Starts here

function expireCookie() {
    document.cookie = "userprofile=; expires=Thu, 01 Jan 1970 00:00:00 UTC; path=/";
    window.location.href = "/Login.html";
}






// Load Arabic CSS dynamically
function loadArabicCSS() {
    if (!document.getElementById('arabic-styles')) {
        const link = document.createElement('link');
        link.id = 'arabic-styles';
        link.rel = 'stylesheet';
        link.href = '/Assets/css/main_ar.css'; // adjust path as needed
        document.head.appendChild(link);
        console.info("Arabic CSS loaded");
    }
}

// Remove Arabic CSS dynamically
function removeArabicCSS() {
    const arabicStyles = document.getElementById('arabic-styles');
    if (arabicStyles) {
        arabicStyles.remove();
        console.info("Arabic CSS removed");
    }
}

function switchBootstrapRTL(isArabic) {
    // console.log("Inside switch arabic-->", isArabic)
    const bootstrapLink = document.getElementById('bootstrap-css');
    // console.log("Bootstrap link--->", bootstrapLink);

    bootstrapLink.href = isArabic
        ? 'https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.rtl.min.css'
        : 'https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css';
}

function applyTranslations(lang) {
    const elements = document.querySelectorAll('[data-i18n]');
    elements.forEach(el => {
        const key = el.getAttribute('data-i18n');
        if (translations[lang] && translations[lang][key]) {
            el.textContent = translations[lang][key];
        }
    });
}



// Apply the language settings: update body dir, toggle CSS, update UI text
function applyLanguage(lang) {
    // console.log("Inside body")
    const body = document.body;
    // console.log("Body Element", body)
    const langBtn = document.getElementById('current-lang-btn');
    console.log("Lang Button", langBtn)

    const isArabic = lang === 'ar';

    switchBootstrapRTL(isArabic);

    if (lang === 'ar') {
        body.setAttribute('dir', 'rtl');
        loadArabicCSS();
        setLanguageLabel(lang)
    } else {
        body.setAttribute('dir', 'ltr');
        removeArabicCSS();
        setLanguageLabel(lang);
    }


    applyTranslations(lang);
    localStorage.setItem('lang', lang);
}
function setLanguageLabel(lang) {
    const langBtn = document.getElementById('current-lang-btn');
    if (langBtn) {
        if (lang === 'ar') {
            langBtn.querySelector('span').textContent = 'العربية';
        } else {
            langBtn.querySelector('span').textContent = 'English';
        }
    }
}


function setLanguageLabel(lang) {
    const langBtn = document.getElementById('current-lang-btn');
    if (langBtn) {
        if (lang === 'ar') {
            langBtn.querySelector('span').textContent = 'العربية';
        } else {
            langBtn.querySelector('span').textContent = 'English';
        }
    }
}

// Initialize on page load
function initLanguageSwitcher() {
    // console.log("Langauge Switcherrrrr")
    const savedLang = localStorage.getItem('lang') || 'ar';
    console.log("saved lang--->", savedLang)

    applyLanguage(savedLang);

    document.querySelectorAll('.lang-select').forEach(item => {
        item.addEventListener('click', function (e) {
            e.preventDefault();
            const selectedLang = this.getAttribute('data-lang');
            applyLanguage(selectedLang);
        });
    });
}

document.addEventListener('DOMContentLoaded', () => {
    setTimeout(() => {
        initLanguageSwitcher();


        const toggleIcons = document.querySelectorAll('.dld-expand-icon');

        toggleIcons.forEach(function (icon) {
            const targetSelector = icon.getAttribute('data-bs-target');
            const collapseElement = document.querySelector(targetSelector);

            if (collapseElement) {
                collapseElement.addEventListener('show.bs.collapse', function () {
                    icon.classList.add('rotated');
                });

                collapseElement.addEventListener('hide.bs.collapse', function () {
                    icon.classList.remove('rotated');
                });
            }
        });
    }, 500);
});


$(document).ready(function () {
    // Assuming your language switcher is in a container with ID 'header'
    $('#lang-container').on('click', '.lang-select', function (e) {
        e.preventDefault();
        const selectedLang = $(this).data('lang');
        applyLanguage(selectedLang);
    });

    // Set default language
    const savedLang = localStorage.getItem('lang') || 'ar';
    applyLanguage(savedLang);
});

// document.addEventListener('DOMContentLoaded', () => {
//     setTimeout(() => {
//         initLanguageSwitcher();

//     }, 500);
// });



$(document).ready(function () {
    console.log("Inside jquery funtion");

    const prevMonthBtn = document.getElementById('prevMonth');
    const nextMonthBtn = document.getElementById('nextMonth');

    if (prevMonthBtn) {
        console.log('prevMonth button exists:', prevMonthBtn);
    } else {
        console.log('prevMonth button NOT FOUND');
    }

    if (nextMonthBtn) {
        console.log('nextMonth button exists:', nextMonthBtn);
    } else {
        console.log('nextMonth button NOT FOUND');
    }


});

function adjustDataView() {
    let currentView = localStorage.getItem('currentView');

    if (!currentView) {
        currentView = 'table';
    }

    const anotherView = currentView === 'table' ? 'card' : 'table';

    // Call the new helper function to handle the view update
    updateViewAndButton(currentView, anotherView);
}

function switchDataView() {
    let currentView = localStorage.getItem('currentView');

    if (!currentView) {
        currentView = 'table';
    }

    const newView = currentView === 'table' ? 'card' : 'table';

    // Call the new helper function to handle the view update
    updateViewAndButton(newView, currentView);

    // This is the unique logic for this function: persisting the new view
    localStorage.setItem('currentView', newView);
}


/**
 * Updates the display of view elements and the toggle button state.
 * @param {string} viewToShow The view type to be displayed (e.g., 'table' or 'card').
 * @param {string} viewToHide The view type to be hidden.
 * Don't called outside this is internal function
 */
function updateViewAndButton(viewToShow, viewToHide) {
    const gridViewBtn = document.getElementById('toggleViewBtn');

    if (!gridViewBtn) return;

    // Toggle the display of the view divs
    document.querySelectorAll(`div[view-type='${viewToShow}']`).forEach(div => {
        div.style.display = '';
    });
    document.querySelectorAll(`div[view-type='${viewToHide}']`).forEach(div => {
        div.style.display = 'none';
    });

    // Update the button icon to match the view we can switch TO
    const newIcon = viewToHide === 'table' ? 'bx bx-table' : 'bx bx-grid-horizontal';
    gridViewBtn.innerHTML = `<i class="${newIcon}"></i>`;

    // Update the Bootstrap tooltip
    const existingTooltip = bootstrap.Tooltip.getInstance(gridViewBtn);
    if (existingTooltip) {
        existingTooltip.dispose();
    }

    new bootstrap.Tooltip(gridViewBtn, {
        title: gridViewBtn.getAttribute(`${viewToHide}-view-text`)
    });
}


// Main JavaScript for datatable functionality
document.addEventListener('DOMContentLoaded', function () {
    console.log("Loaded Datatable.js")
    console.log("Projects Data:",projectsData)
    // Initialize the application
    initApp();

    // Initialize the application
    function initApp() {
        // Update the UI based on initial state
        updateStatusTabs();
        renderProjects();
        setupEventListeners();
    }

    // Set up all event listeners
    function setupEventListeners() {
        // View toggle (Table/Card)
        const gridViewBtn = document.querySelector('.dld-grid-view-btn');
        if (gridViewBtn) {
            gridViewBtn.addEventListener('click', function () {
                toggleView();
            });
        }

        // Status tab filtering
        const statusTabs = document.querySelectorAll('.dld-status-tabs .nav-link');
        statusTabs.forEach(tab => {
            tab.addEventListener('click', function (e) {
                e.preventDefault();

                // Update active tab
                statusTabs.forEach(t => t.classList.remove('active'));
                this.classList.add('active');

                // Extract status from tab text (remove the count)
                const status = this.textContent.split(' ')[0].trim();

                // Update filter and render
                appState.currentFilter = status;
                appState.currentPage = 1; // Reset to first page
                renderProjects();
            });
        });

        // Filter dropdown
        const filterDropdownItems = document.querySelectorAll('#filterDropdown + .dropdown-menu .dropdown-item');
        const filterDropdownButton = document.getElementById('filterDropdown');

        filterDropdownItems.forEach(item => {
            item.addEventListener('click', function (e) {
                e.preventDefault();
                const selectedFilter = this.textContent.trim();
                filterDropdownButton.innerHTML = `<i class="bi bi-funnel"></i> ${selectedFilter}`;

                // Update filter and render
                appState.currentFilter = selectedFilter;
                appState.currentPage = 1; // Reset to first page
                renderProjects();
            });
        });

        // Search functionality
        const searchInput = document.querySelector('input[placeholder="Search"]');

        if (searchInput) {
            searchInput.addEventListener('input', function () {
                appState.searchTerm = this.value.toLowerCase();
                appState.currentPage = 1; // Reset to first page
                renderProjects();
            });

            // Add keyboard shortcut (/) to focus search
            document.addEventListener('keydown', function (e) {
                if (e.key === '/' && document.activeElement !== searchInput) {
                    e.preventDefault();
                    searchInput.focus();
                }
            });
        }

        // Pagination functionality
        setupPaginationListeners();

        // Rows per page dropdown
        const rowsDropdownItems = document.querySelectorAll('#rowsDropdown + .dropdown-menu .dropdown-item');
        const rowsDropdownButton = document.getElementById('rowsDropdown');

        rowsDropdownItems.forEach(item => {
            item.addEventListener('click', function (e) {
                e.preventDefault();
                const selectedRows = parseInt(this.textContent.trim(), 10);
                rowsDropdownButton.textContent = selectedRows;

                // Update items per page and render
                appState.itemsPerPage = selectedRows;
                appState.currentPage = 1; // Reset to first page
                renderProjects();
            });
        });

        // Sortable columns
        const sortableColumns = document.querySelectorAll('th.dld-sortable');

        sortableColumns.forEach(column => {
            column.addEventListener('click', function () {
                // Get column name
                const columnText = this.textContent.trim();
                const columnName = getColumnKeyFromHeader(columnText);

                // Toggle sort direction
                if (appState.sortColumn === columnName) {
                    // Toggle direction if same column
                    appState.sortDirection = appState.sortDirection === 'asc' ? 'desc' : 'asc';
                } else {
                    // New column, default to ascending
                    appState.sortColumn = columnName;
                    appState.sortDirection = 'asc';
                }

                // Update UI
                updateSortIndicators(this);

                // Render sorted projects
                renderProjects();
            });
        });

        // Select all checkbox
        const selectAllCheckbox = document.getElementById('selectAll');
        if (selectAllCheckbox) {
            selectAllCheckbox.addEventListener('change', function () {
                const isChecked = this.checked;

                // Update all visible checkboxes
                const checkboxes = document.querySelectorAll('.dld-project-table tbody .form-check-input, .dld-project-cards .form-check-input');
                checkboxes.forEach(checkbox => {
                    checkbox.checked = isChecked;
                });
            });
        }
    }

    // Setup pagination event listeners
    function setupPaginationListeners() {
        const paginationButtons = document.querySelectorAll('.dld-pagination-controls .btn');

        paginationButtons.forEach(button => {
            button.addEventListener('click', function () {
                if (this.disabled) return;



                const action = this.dataset.action;
                const totalItems = getFilteredProjects().length;
                const maxPage = Math.ceil(totalItems / appState.itemsPerPage);

                switch (action) {
                    case 'first':
                        appState.currentPage = 1;
                        break;
                    case 'prev':
                        appState.currentPage = Math.max(1, appState.currentPage - 1);
                        break;
                    case 'next':
                        appState.currentPage = Math.min(maxPage, appState.currentPage + 1);
                        break;
                    case 'last':
                        appState.currentPage = maxPage;
                        break;
                }


                renderProjects();
            });
        });
    }

    // Toggle between table and card view
    function toggleView() {
        console.log("Toggle View Starts Here");

        appState.currentView = appState.currentView === 'table' ? 'card' : 'table';

        const gridViewBtn = document.querySelector('.dld-grid-view-btn');
        if (gridViewBtn) {
            const newIcon = appState.currentView === 'table' ? 'grid-3x3' : 'table';

            // Remove the old icon element
            gridViewBtn.innerHTML = `<i data-lucide="${newIcon}"></i>`;

            // Re-render Lucide icons (now picks up the new <i>)
            lucide.createIcons();
        }

        renderProjects();
    }


    // Update status tabs with counts
    function updateStatusTabs() {
        const tabs = document.querySelectorAll('.dld-status-tabs .nav-link');

        tabs.forEach(tab => {
            const status = tab.textContent.split(' ')[0].trim();
            const badge = tab.querySelector('.badge');

            if (badge && statusCounts[status]) {
                badge.textContent = statusCounts[status];
            }
        });
    }

    // Update sort indicators in table header
    function updateSortIndicators(activeColumn) {
        const sortableColumns = document.querySelectorAll('th.dld-sortable');

        sortableColumns.forEach(column => {
            const icon = column.querySelector('i');

            if (!icon) return;

            if (column === activeColumn) {
                // Update active column icon
                if (appState.sortDirection === 'asc') {
                    icon.className = 'bi bi-arrow-up';
                } else {
                    icon.className = 'bi bi-arrow-down';
                }
            } else {
                // Reset other columns
                icon.className = 'bi bi-arrow-down-up';
            }
        });
    }

    // Get filtered projects based on current filter and search
    function getFilteredProjects() {
        return projectsData.filter(project => {
            // Filter by status
            const statusMatch = appState.currentFilter === 'All' ||
                project.status === appState.currentFilter ||
                (appState.currentFilter === 'Risk' && project.status === 'At risk');

            // Filter by search term
            const searchMatch = appState.searchTerm === '' ||
                project.name.toLowerCase().includes(appState.searchTerm) ||
                project.status.toLowerCase().includes(appState.searchTerm) ||
                project.pm.name.toLowerCase().includes(appState.searchTerm);

            return statusMatch && searchMatch;
        });
    }

    // Get sorted projects
    function getSortedProjects(projects) {
        if (!appState.sortColumn || appState.sortDirection === 'none') {
            return projects;
        }

        return [...projects].sort((a, b) => {
            let valueA, valueB;

            // Get values based on sort column
            switch (appState.sortColumn) {
                case 'name':
                    valueA = a.name;
                    valueB = b.name;
                    break;
                case 'lastUpdate':
                    valueA = a.lastUpdate;
                    valueB = b.lastUpdate;
                    break;
                default:
                    valueA = a[appState.sortColumn];
                    valueB = b[appState.sortColumn];
            }

            // Compare values
            if (valueA < valueB) {
                return appState.sortDirection === 'asc' ? -1 : 1;
            }
            if (valueA > valueB) {
                return appState.sortDirection === 'asc' ? 1 : -1;
            }
            return 0;
        });
    }

    // Get paginated projects
    function getPaginatedProjects(projects) {
        const startIndex = (appState.currentPage - 1) * appState.itemsPerPage;
        const endIndex = startIndex + appState.itemsPerPage;

        return projects.slice(startIndex, endIndex);
    }

    // Map column header text to data property
    function getColumnKeyFromHeader(headerText) {
        const mapping = {
            'PROJECT NAME': 'name',
            'LAST UPDATE': 'lastUpdate'
        };

        return mapping[headerText] || headerText.toLowerCase();
    }

    // Render projects based on current state
    function renderProjects() {
        // Get filtered and sorted projects
        const filteredProjects = getFilteredProjects();
        const sortedProjects = getSortedProjects(filteredProjects);
        const paginatedProjects = getPaginatedProjects(sortedProjects);

        // Update total count
        appState.totalItems = filteredProjects.length;

        // Render appropriate view
        if (appState.currentView === 'table') {
            renderTableView(paginatedProjects);
        } else {
            renderCardView(paginatedProjects);
        }

        // Update pagination info
        updatePaginationInfo();

        // Setup event listeners for the newly rendered content
        setupProjectInteractions();
    }

    // Render table view
    function renderTableView(projects) {
        const tableContainer = document.querySelector('.table-responsive');
        if (!tableContainer) return;

        // Create table if it doesn't exist
        if (!document.querySelector('.dld-project-table')) {
            tableContainer.innerHTML = `
                <table class="table table-hover dld-project-table ">
                    <thead>
                        <tr>
                            <th scope="col" width="40">
                               
                                <div class="checkbox-container">
                        <input type="checkbox" class="checkbox" id="selectAll">
                    </div>
                            </th>
                            <th scope="col" width="40"></th>
                            <th scope="col" width="40">#</th>
                            <th scope="col" class="dld-sortable">PROJECT NAME <i class="bi bi-arrow-down-up"></i></th>
                            <th scope="col">PM</th>
                            <th scope="col">STATUS <i class="bi bi-info-circle"></i></th>
                            <th scope="col" class="dld-sortable">LAST UPDATE <i class="bi bi-arrow-down-up"></i></th>
                            <th scope="col">RESOURCES</th>
                            <th scope="col">PROJECT TIMELINE <i class="bi bi-info-circle"></i></th>
                            <th scope="col">ESTIMATION</th>
                        </tr>
                    </thead>
                    <tbody></tbody>
                </table>
            `;
        }

        // Get table body
        const tableBody = document.querySelector('.dld-project-table tbody');

        // Clear existing rows
        tableBody.innerHTML = '';

        // Check if there are no projects to display
        if (projects.length === 0) {
            renderNoResults(tableBody);
            return;
        }

        // Add rows for each project
        projects.forEach(project => {
            // Create main row
            const mainRow = document.createElement('tr');
            mainRow.className = 'dld-project-row';
            mainRow.setAttribute('data-project-id', project.id);

            // Create row content
            mainRow.innerHTML = `
                <td>
                    <div class="checkbox-container">
                        <input type="checkbox" class="form-check-input checkbox" >
                    </div>
                </td>
                <td class="dld-expand-cell">
                    <i data-lucide="chevron-right" class="bi bi-chevron-right dld-expand-icon" data-bs-toggle="collapse" data-bs-target="#details${project.id}"></i>
                </td>
                <td class="dld-number-cell">${project.id}</td>
                <td>${project.name}</td>
                <td>
                    <div class="dld-avatar">
                        <img src="${project.pm.avatar}" alt="${project.pm.name}" class="rounded-circle">
                    </div>
                </td>
                <td>
                <!-- This is a comment -->
                <span class="badge ${project.statusClass}"><i class="bi bi-circle-fill"></i><span class="dot"></span> ${project.status}</span>
                </td>
                <td><i class="bi bi-calendar-check text-info"></i> ${project.lastUpdate}</td>
                <td>${project.resources > 0 ? `<span class="badge bg-light text-dark">${project.resources}</span>` : `<div class="dld-add-resource"><i data-lucide="circle-plus" class="bi bi-plus-circle"></i></div>`}</td>
                <td>
                    <div class="d-flex align-items-center">
                        <span class="dld-timeline-date">${project.timeline.start}</span>
                        <i data-lucide="chevron-right" class="bi bi-chevron-right mx-2"></i>
                        <span class="dld-timeline-date">${project.timeline.end}</span>
                    </div>
                </td>
                <td>${project.estimation}</td>
            `;

            // Create details row
            const detailsRow = document.createElement('tr');
            detailsRow.className = 'dld-details-row';
            detailsRow.innerHTML = `
                <td colspan="10" class="p-0">
                    <div id="details${project.id}" class="collapse dld-detail-view">
                        <div class="card card-body">
                            <h5>${project.name} - Details</h5>
                            <p>${project.details.description}</p>
                            <div class="row">
                                <div class="col-md-4">
                                    <h6>Team Members</h6>
                                    <div class="d-flex">
                                        ${project.details.teamMembers.map(member => `
                                            <div class="dld-avatar me-2">
                                                <img src="${member.avatar}" alt="${member.name}" class="rounded-circle">
                                            </div>
                                        `).join('')}
                                        ${project.details.teamMembers.length === 0 ? '<div class="text-muted">No team members assigned</div>' : ''}
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <h6>Key Milestones</h6>
                                    <ul class="list-unstyled">
                                        ${project.details.milestones.map(milestone => `
                                            <li><i class="bi ${milestone.icon} ${milestone.iconClass}"></i> ${milestone.name} - ${milestone.status}</li>
                                        `).join('')}
                                    </ul>
                                </div>
                                <div class="col-md-4">

                                    <h6>Budget Details</h6>
                                    ${project.details.budget.total > 0 ? `
                                        <div class="mb-1">
                    
                    <span class="progress-percentage" >40%</span>
                </div>
                <div class="progress-bar">
                    <div class="progress-fill" style="width: 40%;"></div>
                </div>
                                        <small>Budget spent: $${project.details.budget.spent.toLocaleString()} of $${project.details.budget.total.toLocaleString()}</small>
                                    ` : '<div class="text-muted">No budget allocated</div>'}
                                </div>
                            </div>
                        </div>
                    </div>
                </td>
            `;

            // Add rows to table
            tableBody.appendChild(mainRow);
            tableBody.appendChild(detailsRow);
            lucide.createIcons({ container: mainRow });
        });

        // Show table, hide cards
        if (document.querySelector('.dld-project-cards')) {
            document.querySelector('.dld-project-cards').style.display = 'none';
        }
        tableContainer.style.display = 'block';
    }

    // Render no results message
    function renderNoResults(container) {
        if (appState.currentView === 'table') {
            // For table view
            const noResultsRow = document.createElement('tr');
            noResultsRow.innerHTML = `
                <td colspan="10">
                    <div class="dld-no-results">
                        <i data-lucide="search" ></i>
                        <h4>No results found</h4>
                        <p>Try adjusting your search or filter to find what you're looking for.</p>
                    </div>
                </td>
            `;
            container.appendChild(noResultsRow);
            lucide.createIcons({ container: noResultsRow })
        } else {
            // For card view
            container.innerHTML = `
                <div class="dld-no-results">
                    <i data-lucide="search" ></i>
                    <h4>No results found</h4>
                    <p>Try adjusting your search or filter to find what you're looking for.</p>
                </div>
            `;
            lucide.createIcons({ container });
        }
    }

    // Render card view
    function renderCardView(projects) {
        const tableContainer = document.querySelector('.table-responsive');
        if (!tableContainer) return;

        // Hide table
        tableContainer.style.display = 'none';

        // Create or get card container
        let cardContainer = document.querySelector('.dld-project-cards');
        if (!cardContainer) {
            cardContainer = document.createElement('div');
            cardContainer.className = 'dld-project-cards mt-4';
            tableContainer.parentNode.insertBefore(cardContainer, tableContainer);
        }

        // Show card container
        cardContainer.style.display = 'block';

        // Clear existing cards
        cardContainer.innerHTML = '';

        // Check if there are no projects to display
        if (projects.length === 0) {
            renderNoResults(cardContainer);
            return;
        }

        // Create row for cards
        const row = document.createElement('div');
        row.className = 'row g-3';
        cardContainer.appendChild(row);

        // Add cards for each project
        projects.forEach(project => {
            const cardCol = document.createElement('div');
            cardCol.className = 'col-md-6 col-lg-4';

            cardCol.innerHTML = `
                <div class="card h-100 dld-project-card" data-project-id="${project.id}">
                    <div class="card-header d-flex justify-content-between align-items-center">
                        <div class="checkbox-container">
                        <input type="checkbox" class="checkbox" id="checkbox1">
                    </div>
                    
                        <span class="badge ${project.statusClass}"><i class="bi bi-circle-fill"></i>${project.status}</span>

                    </div>
                    <div class="card-body">
                        <h5 class="card-title">${project.name}</h5>
                        <div class="d-flex align-items-center mb-3">
                            <div class="dld-avatar me-2">
                                <img src="${project.pm.avatar}" alt="${project.pm.name}" class="rounded-circle">
                            </div>
                            <div>
                                <small class="text-muted">Project Manager</small>
                                <div>${project.pm.name}</div>
                            </div>
                        </div>
                        <div class="mb-3">
                            <small class="text-muted">Last Update</small>
                            <div><i class="bi bi-calendar-check text-info"></i> ${project.lastUpdate}</div>
                        </div>
                        <div class="mb-3">
                            <small class="text-muted">Timeline</small>
                            <div class="d-flex align-items-center">
                                <span class="dld-timeline-date">${project.timeline.start}</span>
                               <i data-lucide="chevron-right" class="bi bi-chevron-right mx-2"></i>
                                <span class="dld-timeline-date">${project.timeline.end}</span>
                            </div>
                        </div>
                        <div class="mb-3">
                            <small class="text-muted">Resources</small>
                            <div>${project.resources > 0 ? `<span class="badge bg-light text-dark">${project.resources}</span>` : `<div class="dld-add-resource"><i data-lucide="circle-plus" class="bi bi-plus-circle"></i></div>`}</div>
                        </div>
                    </div>
                    <div class="card-footer d-flex justify-content-between align-items-center">
                        <div>
                            <small class="text-muted">Estimation</small>
                            <div>${project.estimation}</div>
                        </div>
                        <button class="dld-btn dld-btn-sm dld-btn-outline-secondary dld-details-btn" data-bs-toggle="modal" data-bs-target="#detailsModal${project.id}">
                            <i data-lucide="info" class="bi bi-info-circle"></i> Details
                        </button>
                    </div>
                </div>
                
                <!-- Details Modal -->
                <div class="modal fade" id="detailsModal${project.id}" tabindex="-1" aria-labelledby="detailsModalLabel${project.id}" aria-hidden="true">
                    <div class="modal-dialog modal-lg  modal-dialog-centered">
                        <div class="modal-content">
                            <div class="modal-header">
                                <h5 class="modal-title" id="detailsModalLabel${project.id}">${project.name} - Details</h5>
                                <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                            </div>
                            <div class="modal-body">
                                <p>${project.details.description}</p>
                                <div class="row">
                                    <div class="col-md-4">
                                        <h6>Team Members</h6>
                                        <div class="d-flex">
                                            ${project.details.teamMembers.map(member => `
                                                <div class="dld-avatar me-2">
                                                    <img src="${member.avatar}" alt="${member.name}" class="rounded-circle">
                                                </div>
                                            `).join('')}
                                            ${project.details.teamMembers.length === 0 ? '<div class="text-muted">No team members assigned</div>' : ''}
                                        </div>
                                    </div>
                                    <div class="col-md-4">
                                        <h6>Key Milestones</h6>
                                        <ul class="list-unstyled">
                                            ${project.details.milestones.map(milestone => `
                                                <li><i class="bi ${milestone.icon} ${milestone.iconClass}"></i> ${milestone.name} - ${milestone.status}</li>
                                            `).join('')}
                                        </ul>
                                    </div>
                                    <div class="col-md-4">
                                        <h6>Budget Details</h6>
                                        ${project.details.budget.total > 0 ? `
                                           
                                            

                                             <div class="mb-1">
                    
      
                                                <span class="progress-percentage">${project.details.budget.percentSpent}%</span>
                                            </div>
                                            <div class="progress-bar">
                                                <div class="progress-fill" style="width: ${project.details.budget.percentSpent}%;"></div>
                                            </div>


                                            <small>Budget spent: $${project.details.budget.spent.toLocaleString()} of $${project.details.budget.total.toLocaleString()}</small>
                                           
                                        ` : '<div class="text-muted">No budget allocated</div>'}
                                    </div>
                                </div>
                            </div>
                            <div class="modal-footer">
                                <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Close</button>
                            </div>
                        </div>
                    </div>
                </div>
            `;

            row.appendChild(cardCol);
            lucide.createIcons({ container: cardCol })
        });
    }

    // Update pagination information
    function updatePaginationInfo() {
        const totalItems = appState.totalItems;
        const currentPage = appState.currentPage;
        const itemsPerPage = appState.itemsPerPage;

        // Calculate start and end item numbers
        const startItem = totalItems === 0 ? 0 : (currentPage - 1) * itemsPerPage + 1;
        const endItem = Math.min(startItem + itemsPerPage - 1, totalItems);

        // Update pagination text
        const paginationText = document.querySelector('.dld-pagination-container span.ms-3');
        if (paginationText) {
            paginationText.textContent = `${startItem}-${endItem} of ${totalItems}`;
        }

        // Update pagination buttons state
        const prevButtons = document.querySelectorAll('.dld-pagination-controls .btn:nth-child(-n+2)');
        const nextButtons = document.querySelectorAll('.dld-pagination-controls .btn:nth-child(n+3)');

        // Disable/enable previous buttons
        prevButtons.forEach(button => {
            button.disabled = currentPage === 1;
        });

        // Disable/enable next buttons
        const maxPage = Math.ceil(totalItems / itemsPerPage);
        nextButtons.forEach(button => {
            button.disabled = currentPage === maxPage || totalItems === 0;
        });
    }

    // Setup interactions for newly rendered projects
    function setupProjectInteractions() {
        // Expand icon click
        const expandIcons = document.querySelectorAll('.dld-expand-icon');

        expandIcons.forEach(icon => {
            icon.addEventListener('click', function (e) {
                e.stopPropagation(); // Prevent row click

                // Toggle expanded class for arrow rotation
                this.classList.toggle('expanded');

                // Get the parent row
                const row = this.closest('tr');
                if (row) {
                    row.classList.toggle('dld-expanded');
                }

                // Get the target collapse element
                const targetId = this.getAttribute('data-bs-target');
                const targetCollapse = document.querySelector(targetId);

                // Check if this row is already expanded
                const isExpanded = targetCollapse.classList.contains('show');

                // If not expanded, collapse all other rows first
                if (!isExpanded) {
                    // Close all other expanded rows
                    document.querySelectorAll('.dld-detail-view.show').forEach(collapse => {
                        if (collapse.id !== targetId.substring(1)) {
                            // Find the associated toggle row and remove expanded class
                            const toggleRow = document.querySelector(`[data-bs-target="#${collapse.id}"]`).closest('tr');
                            if (toggleRow) {
                                toggleRow.classList.remove('dld-expanded');
                            }

                            // Find the associated icon and remove expanded class
                            const toggleIcon = document.querySelector(`[data-bs-target="#${collapse.id}"]`);
                            if (toggleIcon) {
                                toggleIcon.classList.remove('expanded');
                            }

                            // Use Bootstrap's collapse API to hide
                            bootstrap.Collapse.getInstance(collapse)?.hide();
                        }
                    });
                }
            });
        });

        // Individual checkbox click should not trigger row expansion
        const rowCheckboxes = document.querySelectorAll('.dld-project-table tbody .form-check-input, .dld-project-cards .form-check-input');

        rowCheckboxes.forEach(checkbox => {
            checkbox.addEventListener('click', function (e) {
                e.stopPropagation();
            });
        });
    }
});

/**
 * =================================================================================
 * SHORTCUTS MANAGER - VuexyBase Dashboard
 * =================================================================================
 * Handles the shortcuts dropdown functionality including:
 * - Loading user shortcuts from API
 * - Managing shortcuts (add/remove)
 * - Rendering shortcuts in dropdown
 * - Error handling and user feedback
 * =================================================================================
 */

'use strict';

// Shortcuts Manager Module
window.ShortcutsManager = (function() {
    'use strict';

    // Private variables
    let isInitialized = false;
    let shortcutsCache = null;
    let availableShortcutsCache = null;
    let lastLoadTime = 0;
    const CACHE_DURATION = 30000; // 30 seconds

    // Public API
    return {
        /**
         * Initialize shortcuts functionality
         */
        init: function() {
            if (isInitialized) return;
            
            this.loadUserShortcuts();
            this.setupEventHandlers();
            isInitialized = true;
        },

        /**
         * Load user shortcuts from API with caching
         */
        loadUserShortcuts: async function(forceRefresh = false) {
            const now = Date.now();
            
            // Use cache if available and not expired
            if (!forceRefresh && shortcutsCache && (now - lastLoadTime) < CACHE_DURATION) {
                this.renderShortcuts(shortcutsCache);
                return;
            }

            try {
                const response = await fetch('/api/UserShortcut', {
                    method: 'GET',
                    headers: {
                        'Content-Type': 'application/json',
                        'RequestVerificationToken': this.getRequestVerificationToken()
                    }
                });

                if (!response.ok) {
                    throw new Error(`HTTP error! status: ${response.status}`);
                }

                const shortcuts = await response.json();
                shortcutsCache = shortcuts;
                lastLoadTime = now;
                this.renderShortcuts(shortcuts);
            } catch (error) {
                console.error('Error loading shortcuts:', error);
                this.showError();
            }
        },

        /**
         * Render shortcuts in the dropdown
         */
        renderShortcuts: function(shortcuts) {
            const container = document.getElementById('shortcutsContainer');
            const loading = document.getElementById('shortcutsLoading');
            
            if (!container) return;

            // Hide loading spinner
            if (loading) {
                loading.style.display = 'none';
            }

            if (!shortcuts || shortcuts.length === 0) {
                container.innerHTML = `
                    <div class="shortcuts-empty-state">
                        <i class="ti ti-layout-grid-add"></i>
                        <h6>No shortcuts available</h6>
                        <p>Click the settings icon to add shortcuts</p>
                    </div>
                `;
                return;
            }

            // Render shortcuts in 2x2 grid format
            const shortcutsHtml = shortcuts.map(shortcut => `
                <div class="shortcut-card" onclick="window.location.href='${shortcut.url}'">
                    <div class="shortcut-icon-circle">
                        <i class="${shortcut.icon || 'ti ti-link'}"></i>
                    </div>
                    <h6 class="shortcut-card-title">${this.escapeHtml(shortcut.title)}</h6>
                    <p class="shortcut-card-desc">${this.escapeHtml(shortcut.description || '')}</p>
                </div>
            `).join('');

            container.innerHTML = `
                <div class="shortcuts-grid">
                    ${shortcutsHtml}
                </div>
            `;
        },

        /**
         * Show error message when shortcuts fail to load
         */
        showError: function() {
            const container = document.getElementById('shortcutsContainer');
            const loading = document.getElementById('shortcutsLoading');
            
            if (loading) {
                loading.style.display = 'none';
            }
            
            if (container) {
                container.innerHTML = `
                    <div class="text-center p-3">
                        <div class="text-danger">
                            <i class="ti ti-alert-circle ti-lg mb-2"></i>
                            <p class="mb-0">Failed to load shortcuts</p>
                            <button type="button" class="btn btn-sm btn-outline-primary mt-2" onclick="ShortcutsManager.loadUserShortcuts(true)">
                                <i class="ti ti-refresh me-1"></i>Retry
                            </button>
                        </div>
                    </div>
                `;
            }
        },

        /**
         * Setup event handlers for shortcuts
         */
        setupEventHandlers: function() {
            // Handle manage shortcuts button click
            const manageButton = document.querySelector('.dropdown-shortcuts-manage');
            if (manageButton) {
                manageButton.addEventListener('click', function(e) {
                    e.preventDefault();
                    ShortcutsManager.showManageModal();
                });
            }

            // Handle dropdown show event to refresh shortcuts
            const shortcutsDropdown = document.querySelector('.dropdown-shortcuts');
            if (shortcutsDropdown) {
                shortcutsDropdown.addEventListener('show.bs.dropdown', function() {
                    // Refresh shortcuts when dropdown opens
                    ShortcutsManager.loadUserShortcuts();
                });
            }
        },

        /**
         * Remove a shortcut
         */
        removeShortcut: async function(shortcutId) {
            if (!confirm('Are you sure you want to remove this shortcut?')) {
                return;
            }

            try {
                const response = await fetch(`/api/UserShortcut/${shortcutId}`, {
                    method: 'DELETE',
                    headers: {
                        'Content-Type': 'application/json',
                        'RequestVerificationToken': this.getRequestVerificationToken()
                    }
                });

                if (!response.ok) {
                    throw new Error(`HTTP error! status: ${response.status}`);
                }

                // Clear cache and reload shortcuts
                shortcutsCache = null;
                this.loadUserShortcuts(true);
                
                // Show success message
                this.showToast('success', 'Shortcut removed successfully');
            } catch (error) {
                console.error('Error removing shortcut:', error);
                this.showToast('error', 'Failed to remove shortcut');
            }
        },

        /**
         * Show manage shortcuts modal
         */
        showManageModal: function() {
            // Create modal HTML
            const modalHtml = `
                <div class="modal fade" id="manageShortcutsModal" tabindex="-1" aria-hidden="true">
                    <div class="modal-dialog modal-lg">
                        <div class="modal-content">
                            <div class="modal-header">
                                <h5 class="modal-title">
                                    <i class="ti ti-settings me-2"></i>Manage Shortcuts
                                </h5>
                                <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                            </div>
                            <div class="modal-body">
                                <div id="availableShortcutsContainer">
                                    <div class="text-center p-3">
                                        <div class="spinner-border" role="status">
                                            <span class="visually-hidden">Loading...</span>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="modal-footer">
                                <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Close</button>
                                <button type="button" class="btn btn-primary" onclick="ShortcutsManager.saveShortcuts()">Save Changes</button>
                            </div>
                        </div>
                    </div>
                </div>
            `;

            // Remove existing modal if any
            const existingModal = document.getElementById('manageShortcutsModal');
            if (existingModal) {
                existingModal.remove();
            }

            // Add modal to body
            document.body.insertAdjacentHTML('beforeend', modalHtml);

            // Show modal
            const modal = new bootstrap.Modal(document.getElementById('manageShortcutsModal'));
            modal.show();

            // Load available shortcuts
            this.loadAvailableShortcuts();
        },

        /**
         * Load available shortcuts for management
         */
        loadAvailableShortcuts: async function() {
            try {
                const response = await fetch('/api/UserShortcut/available', {
                    method: 'GET',
                    headers: {
                        'Content-Type': 'application/json',
                        'RequestVerificationToken': this.getRequestVerificationToken()
                    }
                });

                if (!response.ok) {
                    throw new Error(`HTTP error! status: ${response.status}`);
                }

                const availableShortcuts = await response.json();
                availableShortcutsCache = availableShortcuts;
                this.renderAvailableShortcuts(availableShortcuts);
            } catch (error) {
                console.error('Error loading available shortcuts:', error);
                const container = document.getElementById('availableShortcutsContainer');
                if (container) {
                    container.innerHTML = `
                        <div class="alert alert-danger">
                            <i class="ti ti-alert-circle me-2"></i>
                            Failed to load available shortcuts
                        </div>
                    `;
                }
            }
        },

        /**
         * Render available shortcuts in management modal
         */
        renderAvailableShortcuts: function(shortcuts) {
            const container = document.getElementById('availableShortcutsContainer');
            if (!container) return;

            if (!shortcuts || shortcuts.length === 0) {
                container.innerHTML = `
                    <div class="text-center p-3">
                        <div class="text-muted">
                            <i class="ti ti-layout-grid-add ti-lg mb-2"></i>
                            <p class="mb-0">No shortcuts available</p>
                        </div>
                    </div>
                `;
                return;
            }

            const shortcutsHtml = shortcuts.map((shortcut, index) => `
                <div class="col-md-4 col-sm-6 mb-3">
                    <div class="shortcut-option ${shortcut.isSelected ? 'selected' : ''}" onclick="this.querySelector('input').click()">
                        <div class="form-check">
                            <input class="form-check-input" type="checkbox" 
                                   id="shortcut_${index}" 
                                   value="${index}"
                                   ${shortcut.isSelected ? 'checked' : ''}>
                        </div>
                        <div class="shortcut-icon">
                            <i class="${shortcut.icon || 'ti ti-link'}"></i>
                        </div>
                        <h6>${this.escapeHtml(shortcut.title)}</h6>
                        <small>${this.escapeHtml(shortcut.description || '')}</small>
                    </div>
                </div>
            `).join('');

            container.innerHTML = `
                <div class="row">
                    ${shortcutsHtml}
                </div>
            `;

            // Add click handlers for cards
            this.setupCardClickHandlers();
        },

        /**
         * Setup click handlers for shortcut cards
         */
        setupCardClickHandlers: function() {
            const cards = document.querySelectorAll('.shortcut-option');
            cards.forEach(card => {
                const checkbox = card.querySelector('input[type="checkbox"]');
                if (checkbox) {
                    checkbox.addEventListener('change', function() {
                        card.classList.toggle('selected', this.checked);
                    });
                }
            });
        },

        /**
         * Save shortcuts changes
         */
        saveShortcuts: async function() {
            const checkboxes = document.querySelectorAll('#availableShortcutsContainer input[type="checkbox"]:checked');
            
            // Get the full shortcut data for selected items
            const selectedShortcuts = [];
            checkboxes.forEach(checkbox => {
                const shortcutIndex = parseInt(checkbox.value);
                const originalShortcut = availableShortcutsCache?.[shortcutIndex];
                
                if (originalShortcut) {
                    selectedShortcuts.push({
                        controllerName: originalShortcut.controllerName,
                        actionName: originalShortcut.actionName,
                        title: originalShortcut.title,
                        description: originalShortcut.description,
                        url: originalShortcut.url,
                        icon: originalShortcut.icon
                    });
                }
            });

            try {
                const response = await fetch('/api/UserShortcut/bulk-update', {
                    method: 'PUT',
                    headers: {
                        'Content-Type': 'application/json',
                        'RequestVerificationToken': this.getRequestVerificationToken()
                    },
                    body: JSON.stringify({
                        selectedShortcuts: selectedShortcuts
                    })
                });

                if (!response.ok) {
                    throw new Error(`HTTP error! status: ${response.status}`);
                }

                // Close modal
                const modal = bootstrap.Modal.getInstance(document.getElementById('manageShortcutsModal'));
                if (modal) {
                    modal.hide();
                }

                // Clear cache and reload shortcuts
                shortcutsCache = null;
                this.loadUserShortcuts(true);

                // Show success message
                this.showToast('success', 'Shortcuts updated successfully');
            } catch (error) {
                console.error('Error saving shortcuts:', error);
                this.showToast('error', 'Failed to save shortcuts');
            }
        },

        /**
         * Get request verification token
         */
        getRequestVerificationToken: function() {
            const tokenElement = document.querySelector('input[name="__RequestVerificationToken"]');
            return tokenElement ? tokenElement.value : '';
        },

        /**
         * Show toast notification
         */
        showToast: function(type, message) {
            if (typeof toastr !== 'undefined') {
                toastr[type](message);
            } else {
                console.log(`${type.toUpperCase()}: ${message}`);
            }
        },

        /**
         * Escape HTML to prevent XSS
         */
        escapeHtml: function(text) {
            const div = document.createElement('div');
            div.textContent = text;
            return div.innerHTML;
        },

        /**
         * Refresh shortcuts (public method for external use)
         */
        refresh: function() {
            shortcutsCache = null;
            this.loadUserShortcuts(true);
        }
    };
})();

// Initialize shortcuts when DOM is ready
document.addEventListener('DOMContentLoaded', function() {
    ShortcutsManager.init();
});

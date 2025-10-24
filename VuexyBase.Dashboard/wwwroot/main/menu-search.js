/**
 * Menu Search Functionality
 * Handles sidebar menu search with Arabic text normalization and duplicate prevention
 */

$(document).ready(function() {
    const searchInput = $('#menuSearchInput');
    const searchResults = $('#searchResults');
    const clearBtn = $('#clearSearchBtn');
    const menuItems = $('.menu-inner .menu-item');
    const originalMenuItems = menuItems.clone(true, true);
    const layoutWrapper = $('.layout-wrapper');
    const menuSearchContainer = $('.menu-search-container');
    
    // Track menu state to avoid width calculations
    let isMenuExpanded = true;

    // Function to handle search visibility based on menu state
    function updateSearchVisibility() {
        // Check multiple ways to detect collapsed state
        const hasCollapsedClass = layoutWrapper.hasClass('layout-menu-collapsed');
        const hasHiddenClass = layoutWrapper.hasClass('layout-menu-hidden');
        const hasMenuCollapsedClass = $('#layout-menu').hasClass('menu-collapsed');
        
        // Also check if the menu width is collapsed (visual check)
        const menuWidth = $('#layout-menu').width();
        const menuOffsetWidth = $('#layout-menu')[0].offsetWidth;
        const menuClientWidth = $('#layout-menu')[0].clientWidth;
        
        // Check computed styles for additional clues
        const computedStyle = window.getComputedStyle($('#layout-menu')[0]);
        const computedWidth = computedStyle.width;
        const computedMaxWidth = computedStyle.maxWidth;
        
        // More comprehensive collapsed detection
        const isCollapsed = hasCollapsedClass || hasHiddenClass || hasMenuCollapsedClass || 
                          menuWidth < 100 || menuOffsetWidth < 100 || menuClientWidth < 100 ||
                          computedWidth === '84px' || computedMaxWidth === '84px';
        
        if (isCollapsed) {
            // Hide the search when menu is collapsed
            menuSearchContainer.hide();
            menuSearchContainer.addClass('menu-search-hidden');
            
            // Clear search when hiding
            searchInput.val('');
            searchResults.hide();
            clearBtn.hide();
            restoreOriginalMenu();
        } else {
            // Show the search when menu is expanded - use multiple methods
            menuSearchContainer.removeClass('menu-search-hidden');
            menuSearchContainer.css({
                'display': 'block !important',
                'visibility': 'visible !important',
                'opacity': '1 !important'
            });
            menuSearchContainer.show();
        }
    }

    // Listen for menu toggle events
    $(document).on('click', '.layout-menu-toggle', function() {
        // Toggle state and update search immediately
        if (isMenuExpanded) {
            // Menu is expanded, so clicking will collapse it - hide immediately
            menuSearchContainer.hide();
            menuSearchContainer.addClass('menu-search-hidden');
            searchInput.val('');
            searchResults.hide();
            clearBtn.hide();
            restoreOriginalMenu();
            isMenuExpanded = false;
        } else {
            // Menu is collapsed, so clicking will expand it - show after short delay
            isMenuExpanded = true;
            setTimeout(function() {
                menuSearchContainer.removeClass('menu-search-hidden');
                menuSearchContainer.show();
            }, 100);
        }
    });

    // Also listen for swipe gestures that might change menu state
    $(document).on('swipeIn', '.drag-target', function() {
        // Menu expanding - show search
        isMenuExpanded = true;
        menuSearchContainer.removeClass('menu-search-hidden');
        menuSearchContainer.show();
    });

    $(document).on('swipeOut', '#layout-menu', function() {
        // Menu collapsing - hide search immediately
        isMenuExpanded = false;
        menuSearchContainer.hide();
        menuSearchContainer.addClass('menu-search-hidden');
        searchInput.val('');
        searchResults.hide();
        clearBtn.hide();
        restoreOriginalMenu();
    });

    // Initial check for search visibility
    // Set initial state based on current menu width (only once on page load)
    const initialWidth = $('#layout-menu').width();
    isMenuExpanded = initialWidth > 200;
    
    if (!isMenuExpanded) {
        menuSearchContainer.hide();
        menuSearchContainer.addClass('menu-search-hidden');
    }
    
    // Add a periodic check to sync state with actual menu state
    setInterval(function() {
        const currentWidth = $('#layout-menu').width();
        const actuallyExpanded = currentWidth > 200;
        
        if (actuallyExpanded !== isMenuExpanded) {
            isMenuExpanded = actuallyExpanded;
            if (isMenuExpanded) {
                menuSearchContainer.removeClass('menu-search-hidden');
                menuSearchContainer.show();
            } else {
                menuSearchContainer.hide();
                menuSearchContainer.addClass('menu-search-hidden');
                searchInput.val('');
                searchResults.hide();
                clearBtn.hide();
                restoreOriginalMenu();
            }
        }
    }, 100);

    // Store original menu state
    let originalMenuHTML = $('.menu-inner').html();

    // Function to clear search and restore menu
    function clearSearchAndRestore() {
        searchInput.val('');
        searchResults.hide();
        clearBtn.hide();
        restoreOriginalMenu();
    }

    // Function to hide search results when menu collapses
    function hideSearchResults() {
        searchResults.hide();
        clearBtn.hide();
        restoreOriginalMenu();
    }

    // Monitor menu state changes
    function checkMenuState() {
        const isCollapsed = layoutWrapper.hasClass('layout-menu-collapsed');
        const isHidden = layoutWrapper.hasClass('layout-menu-hidden');
        
        if (isCollapsed || isHidden) {
            // Hide search results but keep input value
            hideSearchResults();
        }
    }

    // Check menu state on various events
    $(document).on('click', '.layout-menu-toggle', function() {
        setTimeout(checkMenuState, 100);
    });

    // Check on window resize
    $(window).on('resize', function() {
        setTimeout(checkMenuState, 100);
    });

    // Check on menu toggle events
    $(document).on('shown.bs.offcanvas hidden.bs.offcanvas', function() {
        setTimeout(checkMenuState, 100);
    });

    // Function to normalize Arabic characters for search
    function normalizeArabicText(text) {
        return text
            .toLowerCase()
            .trim()
            // Normalize Alef variations (ا, أ, إ, آ)
            .replace(/[أإآ]/g, 'ا')
            // Normalize Teh Marbuta and Heh (ة, ه)
            .replace(/ة/g, 'ه')
            // Remove diacritics (optional - uncomment if needed)
            // .replace(/[\u064B-\u0652\u0670\u0640]/g, '')
            ;
    }

    // Search function
    function performSearch(query) {
        // Don't perform search if menu is collapsed
        if (layoutWrapper.hasClass('layout-menu-collapsed') || 
            layoutWrapper.hasClass('layout-menu-hidden')) {
            return;
        }

        if (!query || query.trim().length < 2) {
            searchResults.hide();
            clearBtn.hide();
            restoreOriginalMenu();
            return;
        }

        clearBtn.show();
        const searchTerm = normalizeArabicText(query);
        const results = [];

        // Search only the top-level menu items to avoid duplicates
        $('.menu-inner > .menu-item').each(function() {
            const $topLevelItem = $(this);
            const $topLevelLink = $topLevelItem.find('.menu-link');
            
            if ($topLevelLink.length) {
                // Check if this top-level item has children
                const hasChildren = $topLevelItem.find('.menu-sub').length > 0 ||
                                  $topLevelItem.find('.menu-submenu').length > 0 ||
                                  $topLevelItem.find('.submenu').length > 0 ||
                                  $topLevelItem.find('ul').length > 0 ||
                                  $topLevelItem.next('.menu-sub').length > 0 ||
                                  $topLevelItem.children('ul').length > 0 ||
                                  $topLevelItem.find('li').length > 0 ||
                                  $topLevelItem.hasClass('menu-toggle') ||
                                  $topLevelLink.hasClass('menu-toggle') ||
                                  $topLevelLink.attr('href') === 'javascript:void(0);' ||
                                  $topLevelLink.attr('href') === '#';
                
                if (hasChildren) {
                    // This is a parent node - search its children only
                    const $subMenu = $topLevelItem.find('.menu-sub, .menu-submenu, .submenu, ul').first();
                    if ($subMenu.length > 0) {
                        $subMenu.find('.menu-item, li').each(function() {
                            const $subItem = $(this);
                            const $subLink = $subItem.find('.menu-link, a');
                            if ($subLink.length > 0) {
                                const subLinkText = normalizeArabicText($subLink.text());
                                const subLinkHref = $subLink.attr('href');
                                const subIcon = $subLink.find('i, svg').first();

                                if (subLinkText.includes(searchTerm)) {
                                    // Get clean parent text by extracting only the main text from the parent link
                                    const parentText = $topLevelLink.find('div').first().text().trim() || 
                                                     $topLevelLink.contents().filter(function() {
                                                         return this.nodeType === 3; // Text nodes only
                                                     }).text().trim();
                                    
                                    results.push({
                                        element: $subItem,
                                        text: $subLink.text().trim(),
                                        href: subLinkHref,
                                        icon: subIcon.prop('outerHTML') || '<i class="ti ti-link"></i>',
                                        isSubMenu: true,
                                        parentText: parentText
                                    });
                                }
                            }
                        });
                    }
                } else {
                    // This is a leaf node (no children) - add if it matches
                    const linkText = normalizeArabicText($topLevelLink.text());
                    if (linkText.includes(searchTerm)) {
                        results.push({
                            element: $topLevelItem,
                            text: $topLevelLink.text().trim(),
                            href: $topLevelLink.attr('href'),
                            icon: $topLevelLink.find('i, svg').first().prop('outerHTML') || '<i class="ti ti-link"></i>',
                            isSubMenu: false
                        });
                    }
                }
            }
        });

        displaySearchResults(results, searchTerm);
    }

    // Display search results
    function displaySearchResults(results, searchTerm) {
        if (results.length === 0) {
            // Get current culture from a global variable or data attribute
            const currentCulture = window.currentCulture || 'en';
            const noResultsText = currentCulture === 'ar' ? 'لا توجد نتائج' : 'No results found';
            searchResults.html(`<div class="no-results">${noResultsText}</div>`).show();
            hideOriginalMenu();
            return;
        }

        let html = '';
        results.forEach(function(result) {
            const highlightedText = highlightSearchTerm(result.text, searchTerm);
            const pathText = result.isSubMenu ? result.parentText : '';
            
            html += `
                <div class="search-result-item" data-href="${result.href || '#'}">
                    ${result.icon}
                    <div>
                        <div class="result-text">${highlightedText}</div>
                        ${pathText ? `<div class="result-path">${pathText}</div>` : ''}
                    </div>
                </div>
            `;
        });

        searchResults.html(html).show();
        hideOriginalMenu();
    }

    // Highlight search term in results
    function highlightSearchTerm(text, searchTerm) {
        // Create a more flexible regex that handles Arabic character variations
        const normalizedSearchTerm = normalizeArabicText(searchTerm);
        const normalizedText = normalizeArabicText(text);
        
        // Find the position of the match in normalized text
        const matchIndex = normalizedText.indexOf(normalizedSearchTerm);
        if (matchIndex === -1) return text;
        
        // Extract the original characters that correspond to the match
        const originalMatch = text.substring(matchIndex, matchIndex + searchTerm.length);
        
        // Create regex that matches any of the character variations
        let regexPattern = '';
        for (let i = 0; i < normalizedSearchTerm.length; i++) {
            const char = normalizedSearchTerm[i];
            if (char === 'ا') {
                regexPattern += '[اأإآ]';
            } else if (char === 'ه') {
                regexPattern += '[هة]';
            } else {
                regexPattern += char;
            }
        }
        
        const regex = new RegExp(`(${regexPattern})`, 'gi');
        return text.replace(regex, '<mark style="background-color: rgba(115, 103, 240, 0.3); color: #fff; padding: 0;">$1</mark>');
    }

    // Hide original menu
    function hideOriginalMenu() {
        $('.menu-inner').hide();
    }

    // Restore original menu
    function restoreOriginalMenu() {
        $('.menu-inner').show();
    }

    // Event handlers
    searchInput.on('input', function() {
        const query = $(this).val();
        performSearch(query);
    });

    clearBtn.on('click', function() {
        clearSearchAndRestore();
    });

    // Handle result clicks
    $(document).on('click', '.search-result-item', function() {
        const href = $(this).data('href');
        if (href && href !== '#') {
            window.location.href = href;
        }
    });

    // Close search results when clicking outside
    $(document).on('click', function(e) {
        if (!$(e.target).closest('.menu-search-container').length) {
            searchResults.hide();
        }
    });

    // Handle escape key
    searchInput.on('keydown', function(e) {
        if (e.key === 'Escape') {
            clearSearchAndRestore();
        }
    });
});

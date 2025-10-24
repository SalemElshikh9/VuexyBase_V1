(function () {
    'use strict';

    // Configuration
    const MIN_DURATION = 1000; // Minimum 0.5 seconds (500ms)
    const SKELETON_CLASS = 'skeleton-loading';
    const LOADED_CLASS = 'skeleton-loaded';
    
    // Selectors to exclude (layout elements)
    const EXCLUDE_SELECTORS = [
        '.layout-navbar img',
        '.layout-menu img',
        '.app-brand img',
        'nav img',
        '.navbar img',
        '.menu-vertical img',
        '.menu-horizontal img',
        '.avatar img',
        '.user-profile img',
        'header img',
        'footer img'
    ];

    /**
     * Check if an image is WebP or JPG format
     */
    function isSupportedFormat(img) {
        const src = img.src || img.getAttribute('src') || '';
        const lowerSrc = src.toLowerCase();
        
        // Check for WebP and JPG extensions
        return lowerSrc.includes('.webp') || 
               lowerSrc.includes('.jpg') || 
               lowerSrc.includes('.jpeg');
    }

    /**
     * Check if an element should be excluded from skeleton loading
     */
    function shouldExclude(img) {
        // Only apply to WebP and JPG images
        if (!isSupportedFormat(img)) {
            return true;
        }
        
        // Check if image is in any excluded container
        for (let selector of EXCLUDE_SELECTORS) {
            try {
                if (img.closest(selector)) {
                    return true;
                }
            } catch (e) {
                // Selector might not be valid in some cases
                continue;
            }
        }
        
        // Check if image has data attribute to skip skeleton
        if (img.hasAttribute('data-no-skeleton')) {
            return true;
        }
        
        // Don't exclude already loaded images - we still want to show skeleton for min duration
        
        return false;
    }

    /**
     * Apply skeleton loading to an image
     */
    function applySkeletonLoading(img) {
        // Mark as processed first to prevent reprocessing
        if (img.hasAttribute('data-skeleton-processed')) {
            return;
        }
        img.setAttribute('data-skeleton-processed', 'true');
        
        if (shouldExclude(img)) {
            // Make excluded images visible immediately (no skeleton)
            img.style.opacity = '1';
            img.style.visibility = 'visible';
            return;
        }
        
        // Make image hidden (skeleton wrapper will show instead)
        img.style.opacity = '0';
        img.style.visibility = 'hidden';

        // Record start time
        const startTime = Date.now();
        
        // Create wrapper if image doesn't have one
        let wrapper = img.parentElement;
        if (!wrapper || !wrapper.classList.contains('skeleton-wrapper')) {
            wrapper = document.createElement('div');
            wrapper.className = 'skeleton-wrapper';
            
            // Copy classes from image that might affect layout
            const imgClasses = img.className.split(' ').filter(c => 
                c.includes('rounded') || c.includes('avatar') || c.includes('img-')
            );
            if (imgClasses.length > 0) {
                wrapper.classList.add(...imgClasses);
            }
            
            // Preserve original styling and detect parent constraints
            const computedStyle = window.getComputedStyle(img);
            const parent = img.parentElement;
            const parentStyle = parent ? window.getComputedStyle(parent) : null;
            
            // Check if image is in a carousel item or similar container
            const isInCarousel = img.closest('.carousel-item') !== null;
            const isInSwiperSlide = img.closest('.swiper-slide') !== null;
            const isInModal = img.closest('.modal') !== null;
            const isInCard = img.closest('.card') !== null;
            
            // Set display mode
            wrapper.style.display = computedStyle.display === 'block' ? 'block' : 'inline-block';
            
            // Handle dimensions intelligently
            if (isInCarousel || isInSwiperSlide) {
                // In carousel or swiper: wrapper should fill the container
                wrapper.style.width = '100%';
                wrapper.style.height = '100%';
                wrapper.style.position = 'relative';
            } else if (isInModal) {
                // In modal: wrapper should fill available space
                wrapper.style.width = '100%';
                wrapper.style.height = '100%';
                wrapper.style.display = 'block';
            } else {
                // Try to get actual rendered dimensions first
                const rect = img.getBoundingClientRect();
                
                if (rect.width > 0 && rect.height > 0) {
                    // Use rendered dimensions if available
                    wrapper.style.width = rect.width + 'px';
                    wrapper.style.height = rect.height + 'px';
                } else if (img.width && img.width > 0) {
                    // Use natural dimensions
                    wrapper.style.width = img.width + 'px';
                    wrapper.style.height = img.height ? img.height + 'px' : 'auto';
                } else if (computedStyle.width && computedStyle.width !== 'auto') {
                    // Use computed style
                    wrapper.style.width = computedStyle.width;
                    wrapper.style.height = computedStyle.height !== 'auto' ? computedStyle.height : 'auto';
                } else if (img.style.width) {
                    // Use inline styles as last resort
                    wrapper.style.width = img.style.width;
                    wrapper.style.height = img.style.height || 'auto';
                } else {
                    // Default: fill parent
                    wrapper.style.width = '100%';
                    wrapper.style.height = 'auto';
                }
            }
            
            // Copy important CSS properties to maintain layout
            if (computedStyle.objectFit) {
                img.style.objectFit = computedStyle.objectFit;
            }
            
            // Insert wrapper
            img.parentNode.insertBefore(wrapper, img);
            wrapper.appendChild(img);
            
            // Create skeleton overlay
            const overlay = document.createElement('div');
            overlay.className = 'skeleton-overlay';
            wrapper.appendChild(overlay);
            
        }
        
        // Add skeleton class
        img.classList.add(SKELETON_CLASS);

        /**
         * Handle image load completion
         */
        function handleImageLoad() {
            const elapsedTime = Date.now() - startTime;
            const remainingTime = Math.max(0, MIN_DURATION - elapsedTime);
            
            // Wait for minimum duration before removing skeleton
            setTimeout(() => {
                img.classList.remove(SKELETON_CLASS);
                img.classList.add(LOADED_CLASS);
                
                // Ensure image maintains proper dimensions
                const wrapper = img.closest('.skeleton-wrapper');
                const isInCarousel = img.closest('.carousel-item') !== null;
                const isInSwiperSlide = img.closest('.swiper-slide') !== null;
                const isInModal = img.closest('.modal') !== null;
                
                if (isInCarousel || isInSwiperSlide || isInModal) {
                    // In carousel/swiper/modal: ensure image fills container
                    img.style.width = '100%';
                    img.style.height = '100%';
                    img.style.objectFit = 'cover';
                } else {
                    // Ensure image displays properly
                    const computedStyle = window.getComputedStyle(img);
                    if (!img.style.width && computedStyle.display === 'block') {
                        img.style.width = '100%';
                    }
                }
                
                // Make image visible immediately
                img.style.opacity = '1';
                img.style.visibility = 'visible';
                img.style.display = ''; // Clear any display none
                
                // Remove skeleton overlay and background
                if (wrapper) {
                    // Remove background for PNG transparency
                    wrapper.classList.add('skeleton-loaded');
                    
                    const overlay = wrapper.querySelector('.skeleton-overlay');
                    if (overlay) {
                        overlay.style.opacity = '0';
                        overlay.style.transform = 'scale(0.95)';
                        setTimeout(() => overlay.remove(), 300);
                    }
                }
                
                // Remove loaded class after animation completes
                setTimeout(() => {
                    img.classList.remove(LOADED_CLASS);
                }, 400);
            }, remainingTime);
        }

        /**
         * Handle image load error
         */
        function handleImageError() {
            const elapsedTime = Date.now() - startTime;
            const remainingTime = Math.max(0, MIN_DURATION - elapsedTime);
            
            setTimeout(() => {
                img.classList.remove(SKELETON_CLASS);
                img.classList.add('skeleton-error');
                
                // Ensure image maintains proper dimensions even on error
                const wrapper = img.closest('.skeleton-wrapper');
                const isInCarousel = img.closest('.carousel-item') !== null;
                const isInSwiperSlide = img.closest('.swiper-slide') !== null;
                const isInModal = img.closest('.modal') !== null;
                
                if (isInCarousel || isInSwiperSlide || isInModal) {
                    // In carousel/swiper/modal: ensure image fills container
                    img.style.width = '100%';
                    img.style.height = '100%';
                    img.style.objectFit = 'cover';
                }
                
                // Make image visible even on error (will show placeholder/error icon)
                img.style.opacity = '0.3';
                img.style.visibility = 'visible';
                img.style.display = ''; // Clear any display none
                
                // Remove skeleton overlay and background
                if (wrapper) {
                    wrapper.classList.add('skeleton-loaded');
                    
                    const overlay = wrapper.querySelector('.skeleton-overlay');
                    if (overlay) {
                        overlay.style.opacity = '0';
                        overlay.style.transform = 'scale(0.95)';
                        setTimeout(() => overlay.remove(), 300);
                    }
                }
            }, remainingTime);
        }

        // Check if image is already loaded
        if (img.complete && img.naturalHeight !== 0) {
            handleImageLoad();
        } else if (img.complete && img.naturalHeight === 0) {
            // Image failed to load
            console.log('Image failed to load:', img.src);
            handleImageError();
        } else {
            // Image is still loading
            console.log('Image loading:', img.src);
            img.addEventListener('load', handleImageLoad, { once: true });
            img.addEventListener('error', handleImageError, { once: true });
            
            // Fallback timeout in case load event doesn't fire
            setTimeout(() => {
                if (img.classList.contains(SKELETON_CLASS)) {
                    console.log('Fallback timeout for:', img.src);
                    if (img.complete && img.naturalHeight !== 0) {
                        handleImageLoad();
                    } else {
                        handleImageError();
                    }
                }
            }, 10000); // 10 second timeout
        }
    }

    /**
     * Initialize skeleton loading for all images
     */
    function initializeSkeletonLoading() {
        // Find all images in the page content
        const images = document.querySelectorAll('img');
        
        images.forEach(img => {
            applySkeletonLoading(img);
        });
    }

    /**
     * Watch for dynamically added images (AJAX content, modals, etc.)
     */
    function observeDynamicImages() {
        // Use MutationObserver to detect new images
        const observer = new MutationObserver((mutations) => {
            mutations.forEach((mutation) => {
                mutation.addedNodes.forEach((node) => {
                    if (node.nodeType === 1) { // Element node
                        // Check if the node itself is an image
                        if (node.tagName === 'IMG') {
                            applySkeletonLoading(node);
                        }
                        // Check for images within the node
                        const images = node.querySelectorAll('img');
                        images.forEach(img => applySkeletonLoading(img));
                    }
                });
            });
        });

        // Start observing the document body
        observer.observe(document.body, {
            childList: true,
            subtree: true
        });
    }

    /**
     * Re-initialize on modal/offcanvas shown
     */
    function handleDynamicContent() {
        // Bootstrap modals
        document.addEventListener('shown.bs.modal', function() {
            setTimeout(initializeSkeletonLoading, 50);
        });

        // Bootstrap offcanvas
        document.addEventListener('shown.bs.offcanvas', function() {
            setTimeout(initializeSkeletonLoading, 50);
        });

        // jQuery events (if jQuery is available)
        if (window.jQuery) {
            $(document).on('shown.bs.modal shown.bs.offcanvas', function() {
                setTimeout(initializeSkeletonLoading, 50);
            });
        }
    }

    /**
     * Initialize everything when DOM is ready
     */
    function init() {
        if (document.readyState === 'loading') {
            document.addEventListener('DOMContentLoaded', function() {
                initializeSkeletonLoading();
                observeDynamicImages();
                handleDynamicContent();
            });
        } else {
            initializeSkeletonLoading();
            observeDynamicImages();
            handleDynamicContent();
        }
    }

    // Public API
    window.SkeletonLoader = {
        init: init,
        apply: applySkeletonLoading,
        applyToContainer: function(container) {
            const images = container.querySelectorAll('img');
            images.forEach(img => applySkeletonLoading(img));
        }
    };

    // Auto-initialize
    init();

})();


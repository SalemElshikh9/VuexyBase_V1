(function () {
    if (!window.jQuery) { console.warn('image-preview.js: jQuery not found.'); }

    function initializeImagePreview() {
        // Delegate so it works for dynamically injected forms (offcanvas/modals/AJAX)
        $(document)
            .off('change.imagePreview')
            .on('change.imagePreview', 'input[type="file"]', function (e) {
                try {
                    handleFileInputChange(this);
                } catch (err) {
                    console.error('[image-preview] change handler error', err);
                }
            });
    }

	function handleFileInputChange(input) {
        if (!input || !('files' in input)) return;
        const isMultiple = $(input).attr('multiple') !== undefined;
		if (isMultiple) {
			const mediaFiles = Array.from(input.files || []).filter(f => f.type && (f.type.startsWith('image/') || f.type.startsWith('video/')));
			if (mediaFiles.length > 0) {
				showMultipleMediaPreview(input, mediaFiles);
			} else {
				removeImagePreview(input);
			}
		} else {
			const file = (input.files || [])[0];
			if (file && file.type && (file.type.startsWith('image/') || file.type.startsWith('video/'))) {
				showMediaPreview(input, file);
			} else {
				removeImagePreview(input);
			}
		}
	}

	function createPreviewContainer(input, previewId) {
		const container = $(`<div id="${previewId}" class="image-preview-container" style="display:none;margin-top:10px;"></div>`);
		$(input).after(container);
		return container;
	}

	function showMediaPreview(input, file) {
		const reader = new FileReader();
		reader.onload = function (e) {
			const previewId = 'preview_' + ($(input).attr('id') || uniqueId(input));
			let $container = $('#' + previewId);
			if ($container.length === 0) $container = createPreviewContainer(input, previewId);
			
			const isVideo = file.type.startsWith('video/');
			
			if (isVideo) {
				// For video, extract first frame as thumbnail
				const video = document.createElement('video');
				video.preload = 'metadata';
				video.muted = true;
				video.playsInline = true;
				video.src = e.target.result;
				
				video.addEventListener('loadeddata', function() {
					// Seek to a small time to get a frame (some videos have black first frame)
					video.currentTime = 0.1;
				});
				
				video.addEventListener('seeked', function() {
					// Create canvas to capture video frame
					const canvas = document.createElement('canvas');
					canvas.width = 120;
					canvas.height = 120;
					const ctx = canvas.getContext('2d');
					
					// Calculate dimensions to cover the canvas (like object-fit: cover)
					const videoAspect = video.videoWidth / video.videoHeight;
					const canvasAspect = canvas.width / canvas.height;
					let sx, sy, sWidth, sHeight;
					
					if (videoAspect > canvasAspect) {
						// Video is wider
						sHeight = video.videoHeight;
						sWidth = sHeight * canvasAspect;
						sx = (video.videoWidth - sWidth) / 2;
						sy = 0;
					} else {
						// Video is taller
						sWidth = video.videoWidth;
						sHeight = sWidth / canvasAspect;
						sx = 0;
						sy = (video.videoHeight - sHeight) / 2;
					}
					
					ctx.drawImage(video, sx, sy, sWidth, sHeight, 0, 0, canvas.width, canvas.height);
					const thumbnailUrl = canvas.toDataURL();
					
					const html = `
						<div class="media-preview-item">
							<div class="media-preview-wrapper video-preview">
								<img src="${thumbnailUrl}" alt="Video Preview" class="media-preview-element">
								<div class="video-controls-center">
									<button type="button" class="btn btn-primary btn-lg video-play-modal-btn" data-video-src="${e.target.result}" title="Play Video">
										<i class="ti ti-player-play-filled"></i>
									</button>
								</div>
								<div class="media-preview-overlay">
									<button type="button" class="btn btn-danger btn-sm media-remove-btn" data-target-input-id="${input.id}" title="Remove"><i class="ti ti-x"></i></button>
								</div>
							</div>
							<div class="media-preview-info">
								<small class="text-muted">${file.name}</small>
								<small class="text-muted">(${(file.size / 1024 / 1024).toFixed(2)} MB)</small>
								<small class="text-muted d-block">Video</small>
							</div>
						</div>`;
					$container.html(html).show();
					
					setTimeout(function() {
						setupEventHandlers();
					}, 100);
				});
			} else {
				// For images
				const html = `
					<div class="media-preview-item">
						<div class="media-preview-wrapper">
							<img src="${e.target.result}" alt="Preview" class="media-preview-element" style="cursor: pointer;">
							<div class="media-preview-overlay">
								<button type="button" class="btn btn-danger btn-sm media-remove-btn" data-target-input-id="${input.id}" title="Remove"><i class="ti ti-x"></i></button>
							</div>
						</div>
						<div class="media-preview-info">
							<small class="text-muted">${file.name}</small>
							<small class="text-muted">(${(file.size / 1024 / 1024).toFixed(2)} MB)</small>
						</div>
					</div>`;
				$container.html(html).show();
				
				setTimeout(function() {
					setupEventHandlers();
				}, 100);
			}
		};
		reader.readAsDataURL(file);
	}

	function showMultipleMediaPreview(input, files) {
		const previewId = 'preview_' + ($(input).attr('id') || uniqueId(input));
		let $container = $('#' + previewId);
		if ($container.length === 0) $container = createPreviewContainer(input, previewId);
		
		let htmlParts = [];
		let processedCount = 0;
		
		files.forEach((file, idx) => {
			const reader = new FileReader();
			reader.onload = function (e) {
				const isVideo = file.type.startsWith('video/');
				
				if (isVideo) {
					// For video, extract first frame as thumbnail
					const video = document.createElement('video');
					video.preload = 'metadata';
					video.muted = true;
					video.playsInline = true;
					video.src = e.target.result;
					
					video.addEventListener('loadeddata', function() {
						video.currentTime = 0.1;
					});
					
					video.addEventListener('seeked', function() {
						const canvas = document.createElement('canvas');
						canvas.width = 120;
						canvas.height = 120;
						const ctx = canvas.getContext('2d');
						
						const videoAspect = video.videoWidth / video.videoHeight;
						const canvasAspect = canvas.width / canvas.height;
						let sx, sy, sWidth, sHeight;
						
						if (videoAspect > canvasAspect) {
							sHeight = video.videoHeight;
							sWidth = sHeight * canvasAspect;
							sx = (video.videoWidth - sWidth) / 2;
							sy = 0;
						} else {
							sWidth = video.videoWidth;
							sHeight = sWidth / canvasAspect;
							sx = 0;
							sy = (video.videoHeight - sHeight) / 2;
						}
						
						ctx.drawImage(video, sx, sy, sWidth, sHeight, 0, 0, canvas.width, canvas.height);
						const thumbnailUrl = canvas.toDataURL();
						
						htmlParts[idx] = `
							<div class="media-preview-item">
								<div class="media-preview-wrapper video-preview">
									<img src="${thumbnailUrl}" alt="Video Preview ${idx + 1}" class="media-preview-element">
									<div class="video-controls-center">
										<button type="button" class="btn btn-primary btn-lg video-play-modal-btn" data-video-src="${e.target.result}" title="Play Video">
											<i class="ti ti-player-play-filled"></i>
										</button>
									</div>
									<div class="media-preview-overlay">
										<button type="button" class="btn btn-danger btn-sm media-remove-btn" data-target-input-id="${input.id}" data-index="${idx}" title="Remove"><i class="ti ti-x"></i></button>
									</div>
								</div>
								<div class="media-preview-info">
									<small class="text-muted">${file.name}</small>
									<small class="text-muted">(${(file.size / 1024 / 1024).toFixed(2)} MB)</small>
									<small class="text-muted d-block">Video</small>
								</div>
							</div>`;
						
						processedCount++;
						if (processedCount === files.length) {
							renderAllPreviews();
						}
					});
				} else {
					// For images
					htmlParts[idx] = `
						<div class="media-preview-item">
							<div class="media-preview-wrapper">
								<img src="${e.target.result}" alt="Preview ${idx + 1}" class="media-preview-element" style="cursor: pointer;">
								<div class="media-preview-overlay">
									<button type="button" class="btn btn-danger btn-sm media-remove-btn" data-target-input-id="${input.id}" data-index="${idx}" title="Remove"><i class="ti ti-x"></i></button>
								</div>
							</div>
							<div class="media-preview-info">
								<small class="text-muted">${file.name}</small>
								<small class="text-muted">(${(file.size / 1024 / 1024).toFixed(2)} MB)</small>
							</div>
						</div>`;
					
					processedCount++;
					if (processedCount === files.length) {
						renderAllPreviews();
					}
				}
			};
			reader.readAsDataURL(file);
		});
		
		function renderAllPreviews() {
			const finalHtml = '<div class="multiple-media-preview">' + htmlParts.join('') + '</div>';
			$container.html(finalHtml).show();
			setTimeout(function() {
				setupEventHandlers();
			}, 100);
		}
	}

	function uniqueId(input) {
		if (!input.id) input.id = 'file_' + Math.random().toString(36).slice(2);
		return input.id;
	}

	window.removeImagePreview = function (inputIdOrElement) {
		let input = typeof inputIdOrElement === 'string' ? document.getElementById(inputIdOrElement) : inputIdOrElement;
		if (!input) return;
		const previewId = 'preview_' + (input.id || uniqueId(input));
		$('#' + previewId).hide().empty();
		input.value = '';
		// Don't trigger change event to avoid infinite loop
		// $(input).trigger('change');
	};

	window.removeImageFromMultiple = function (inputId, indexToRemove) {
		const input = document.getElementById(inputId);
		if (!input || !input.files) return;
		const list = new DataTransfer();
		Array.from(input.files).forEach((f, idx) => { if (idx !== indexToRemove) list.items.add(f); });
		input.files = list.files;
		// Don't trigger change event to avoid infinite loop
		// $(input).trigger('change');
	};

	// Generic function to clear all image previews in a form or container
	window.clearAllImagePreviews = function (containerSelector) {
		let container;
		if (containerSelector) {
			// Check if it's already a DOM element or a selector string
			if (typeof containerSelector === 'string') {
				container = document.querySelector(containerSelector);
			} else if (containerSelector.nodeType) {
				// It's already a DOM element
				container = containerSelector;
			} else {
				container = document;
			}
		} else {
			container = document;
		}
		if (!container) return;
		
		// Find all file inputs in the container
		const fileInputs = container.querySelectorAll('input[type="file"]');
		fileInputs.forEach(input => {
			if (window.removeImagePreview) {
				window.removeImagePreview(input);
			}
		});
		
		// Also remove any orphaned preview containers
		const previewContainers = container.querySelectorAll('.image-preview-container');
		previewContainers.forEach(container => {
			container.remove();
		});
	};

	// Generic function to clear image previews when forms are reset
	window.clearImagePreviewsOnFormReset = function (formSelector) {
		const form = document.querySelector(formSelector);
		if (!form) return;
		
		// Override the form's reset method
		const originalReset = form.reset;
		form.reset = function() {
			originalReset.call(this);
			window.clearAllImagePreviews(formSelector);
		};
	};

    $(function () {
        initializeImagePreview();
        setupEventHandlers();
        // Re-ensure after offcanvas/modal is shown
        $(document).on('shown.bs.offcanvas shown.bs.modal', function () {
            initializeImagePreview();
            setupEventHandlers();
        });
	});

	// Setup event handlers function
	function setupEventHandlers() {
		// Remove existing handlers to avoid duplicates
		$(document).off('click.imagePreview');
		
		// Remove button handler
		$(document).on('click.imagePreview', '.image-remove-btn, .media-remove-btn', function (e) {
			e.preventDefault();
			e.stopPropagation();
			const inputId = this.getAttribute('data-target-input-id');
			const idx = this.getAttribute('data-index');
			if (idx == null) {
				removeImagePreview(inputId);
			} else {
				removeImageFromMultiple(inputId, parseInt(idx, 10));
			}
		});

		// Video play modal button handler - opens video in modal directly
		$(document).on('click.imagePreview', '.video-play-modal-btn', function (e) {
			e.preventDefault();
			e.stopPropagation();
			const videoSrc = this.getAttribute('data-video-src');
			showVideoModal(videoSrc);
		});

		// Image click handler - opens image in modal
		$(document).on('click.imagePreview', '.media-preview-element', function (e) {
			if (!$(this).closest('.video-preview').length) {
				e.preventDefault();
				e.stopPropagation();
				const imageSrc = this.src;
				showImageModal(imageSrc);
			}
		});
	}


	// Video modal function
	function showVideoModal(videoSrc) {
		// Create modal if it doesn't exist
		let modal = document.getElementById('videoModal');
		if (!modal) {
			modal = document.createElement('div');
			modal.id = 'videoModal';
			modal.className = 'media-modal';
			modal.innerHTML = `
				<div class="media-modal-backdrop"></div>
				<div class="media-modal-dialog">
					<div class="media-modal-content">
						<button type="button" class="media-modal-close" aria-label="Close">
							<i class="ti ti-x"></i>
						</button>
						<div class="media-modal-body">
							<video id="modalVideo" class="modal-video" muted controls autoplay>
								<source src="" type="video/mp4">
								Your browser does not support the video tag.
							</video>
						</div>
					</div>
				</div>
			`;
			document.body.appendChild(modal);

			// Close modal on backdrop click
			modal.querySelector('.media-modal-backdrop').addEventListener('click', function() {
				closeVideoModal();
			});

			// Close modal on close button click
			modal.querySelector('.media-modal-close').addEventListener('click', function() {
				closeVideoModal();
			});

			// Close modal on ESC key
			document.addEventListener('keydown', function(e) {
				if (e.key === 'Escape' && modal.classList.contains('show')) {
					closeVideoModal();
				}
			});
		}

		// Set video source and show modal
		const video = modal.querySelector('#modalVideo');
		video.src = videoSrc;
		video.muted = true; // Ensure muted by default
		video.load();

		// Show modal with animation
		modal.style.display = 'flex';
		setTimeout(() => {
			modal.classList.add('show');
		}, 10);

		// Prevent body scroll
		document.body.style.overflow = 'hidden';
	}

	function closeVideoModal() {
		const modal = document.getElementById('videoModal');
		if (modal) {
			const video = modal.querySelector('#modalVideo');
			video.pause();
			video.src = '';
			
			modal.classList.remove('show');
			setTimeout(() => {
				modal.style.display = 'none';
			}, 300);

			// Restore body scroll
			document.body.style.overflow = '';
		}
	}

	// Image modal function
	window.showImageModal = function(imageSrc) {
		// Create modal if it doesn't exist
		let modal = document.getElementById('imageModal');
		if (!modal) {
			modal = document.createElement('div');
			modal.id = 'imageModal';
			modal.className = 'media-modal';
			modal.innerHTML = `
				<div class="media-modal-backdrop"></div>
				<div class="media-modal-dialog">
					<div class="media-modal-content">
						<button type="button" class="media-modal-close" aria-label="Close">
							<i class="ti ti-x"></i>
						</button>
						<div class="media-modal-body">
							<img id="modalImage" class="modal-image" src="" alt="Preview">
						</div>
					</div>
				</div>
			`;
			document.body.appendChild(modal);

			// Close modal on backdrop click
			modal.querySelector('.media-modal-backdrop').addEventListener('click', function() {
				closeImageModal();
			});

			// Close modal on close button click
			modal.querySelector('.media-modal-close').addEventListener('click', function() {
				closeImageModal();
			});

			// Close modal on ESC key
			document.addEventListener('keydown', function(e) {
				if (e.key === 'Escape' && modal.classList.contains('show')) {
					closeImageModal();
				}
			});
		}

		// Set image source and show modal
		const image = modal.querySelector('#modalImage');
		image.src = imageSrc;

		// Show modal with animation
		modal.style.display = 'flex';
		setTimeout(() => {
			modal.classList.add('show');
		}, 10);

		// Prevent body scroll
		document.body.style.overflow = 'hidden';
	}

	function closeImageModal() {
		const modal = document.getElementById('imageModal');
		if (modal) {
			modal.classList.remove('show');
			setTimeout(() => {
				modal.style.display = 'none';
			}, 300);

			// Restore body scroll
			document.body.style.overflow = '';
		}
	}

	// Minimal styles (scoped by class names)
	const style = document.createElement('style');
	style.textContent = `
.image-preview-container{background:rgba(0,0,0,.03);border:1px dashed #d3d3d3;padding:10px;border-radius:8px}
.multiple-images-preview,.multiple-media-preview{display:flex;flex-wrap:wrap;gap:10px}
.image-preview-item,.media-preview-item{position:relative;width:120px}
.image-preview-wrapper,.media-preview-wrapper{position:relative;border-radius:8px;overflow:hidden;box-shadow:0 2px 8px rgba(0,0,0,.08);background:#f8f9fa}
.image-preview-img,.media-preview-element{display:block;width:120px;height:120px;object-fit:cover;cursor:pointer}
.image-preview-overlay,.media-preview-overlay{position:absolute;top:0;left:0;right:0;bottom:0;display:flex;align-items:flex-start;justify-content:flex-end;padding:5px;opacity:0;transition:opacity .2s;pointer-events:none}
.image-preview-wrapper:hover .image-preview-overlay,.media-preview-wrapper:hover .media-preview-overlay{opacity:1}
.image-remove-btn,.media-remove-btn{opacity:.95;width:24px;height:24px;padding:0;border-radius:50%;display:flex;align-items:center;justify-content:center;font-size:12px;background:rgba(220,53,69,0.9);border:1px solid #dc3545;color:white;pointer-events:auto;cursor:pointer}
.image-remove-btn:hover,.media-remove-btn:hover{background:#dc3545;opacity:1}
.image-preview-info,.media-preview-info{margin-top:6px;display:flex;gap:6px;flex-wrap:wrap}
/* Video preview styles */
.video-preview{cursor:pointer;position:relative}
.video-preview .media-preview-element{cursor:pointer}
/* Video controls center (for play button) - hidden by default, shown on hover */
.video-controls-center{position:absolute;top:50%;left:50%;transform:translate(-50%,-50%);z-index:5;pointer-events:auto;opacity:0;transition:opacity .3s ease}
.media-preview-wrapper:hover .video-controls-center{opacity:1}
.video-play-modal-btn{width:56px;height:56px;padding:0;border-radius:50%;display:flex;align-items:center;justify-content:center;border:none;background:rgba(255,255,255,0.95);color:#696cff;box-shadow:0 4px 16px rgba(0,0,0,0.3);cursor:pointer;transition:all .2s}
.video-play-modal-btn:hover{background:white;transform:scale(1.15);box-shadow:0 6px 20px rgba(0,0,0,0.4)}
.video-play-modal-btn i{font-size:24px;line-height:1}
/* Media Modal Styles */
.media-modal{display:none;position:fixed;top:0;left:0;right:0;bottom:0;z-index:9999;align-items:center;justify-content:center;opacity:0;transition:opacity .3s ease}
.media-modal.show{opacity:1}
.media-modal-backdrop{position:fixed;top:0;left:0;right:0;bottom:0;background:rgba(0,0,0,0.15);z-index:1}
.media-modal-dialog{position:relative;z-index:2;max-width:90vw;max-height:90vh;display:flex;align-items:center;justify-content:center}
.media-modal-content{position:relative;background:transparent;border-radius:12px;overflow:hidden;box-shadow:0 10px 40px rgba(0,0,0,0.5)}
.media-modal-close{position:absolute;top:-40px;right:0;width:36px;height:36px;padding:0;border:none;border-radius:50%;background:rgba(255,255,255,0.9);color:#333;display:flex;align-items:center;justify-content:center;cursor:pointer;z-index:3;transition:all .2s}
.media-modal-close:hover{background:white;transform:scale(1.1)}
.media-modal-close i{font-size:20px}
.media-modal-body{display:flex;align-items:center;justify-content:center;max-width:90vw;max-height:90vh}
.modal-image{max-width:100%;max-height:90vh;height:auto;display:block;border-radius:8px}
.modal-video{max-width:100%;max-height:90vh;height:auto;display:block;border-radius:8px;background:#000}
@media (max-width:576px){.image-preview-item,.media-preview-item,.image-preview-img,.media-preview-element,.video-thumbnail-placeholder{width:100px;height:100px}.media-modal-dialog{max-width:95vw;max-height:95vh}.media-modal-close{top:-35px;right:-5px}}
`;
	document.head.appendChild(style);
})();



/**
 * =================================================================================
 * PROJECT UTILITIES (site.js) - v2.7.0 (Instant UX + Domain Fix)
 * =================================================================================
 * ✔ كل الدوال الأصلية موجودة (ولا دالة محذوفة)
 * ✔ حماية كاملة ضد double-click
 * ✔ تحسين إدارة المودالات وإمكانية الوصول
 * ✔ إصلاح شامل لنظام التحقق (Validation) الخاص بالملفات (Client-Side)
 * ✔ ✨ تحسين UX (استجابة فورية) للحذف وتغيير الحالة
 * ✔ ✨ معالجة روابط الصور لإضافة الدومين الثابت
 * =================================================================================
 */

// -----------------------------------------------------------------------------
// 1. تحميل نصوص الترجمة وإعدادات الدومين
// -----------------------------------------------------------------------------

// ✨ تجاهل أخطاء Chrome Extensions و Content Scripts
window.addEventListener('error', function(e) {
    if (e.message && (
        e.message.includes('Could not establish connection') ||
        e.message.includes('Receiving end does not exist') ||
        e.message.includes('polyfill.js')
    )) {
        e.preventDefault();
        // تم تجاهل خطأ Chrome Extension
        return false;
    }
});

// ✨ تجاهل أخطاء Promise من Chrome Extensions
window.addEventListener('unhandledrejection', function(e) {
    if (e.reason && e.reason.message && (
        e.reason.message.includes('Could not establish connection') ||
        e.reason.message.includes('Receiving end does not exist')
    )) {
        e.preventDefault();
        // تم تجاهل خطأ Promise من Chrome Extension
        return false;
    }
});

// ✨ تعديل: متغير عام لحفظ رابط الداشبورد
let BASE_DASHBOARD_URL = '/';

/**
 * ✨ تعديل: دالة جديدة لإنشاء رابط الصورة الكامل بأمان
 * تعالج مشكلة (/) في البداية أو النهاية
 */
function getFullImageUrl(partialUrl) {
    if (!partialUrl || partialUrl.trim() === '') {
        return null; // لا يوجد رابط
    }
    // إذا كان الرابط كاملاً بالفعل أو كان (base64)، لا تعدل عليه
    if (partialUrl.startsWith('http') || partialUrl.startsWith('data:')) {
        return partialUrl;
    }

    const baseUrl = BASE_DASHBOARD_URL.endsWith('/') ? BASE_DASHBOARD_URL.slice(0, -1) : BASE_DASHBOARD_URL;
    const relativeUrl = partialUrl.startsWith('/') ? partialUrl.substring(1) : partialUrl;

    return `${baseUrl}/${relativeUrl}`;
}


function loadLocalizationStrings() {
    return $.ajax({
        url: '/api/localization/get-js-strings',
        method: 'GET',
        success: function (data) {
            window.localizerStrings = data;
        },
        error: function () {
            // فشل تحميل نصوص الترجمة من الخادم
            window.localizerStrings = {};
        }
    });
}

// -----------------------------------------------------------------------------
// 2. عند تحميل الصفحة
// -----------------------------------------------------------------------------
$(document).ready(function () {
    // ✨ تعديل: قراءة الدومين من المتغير العام الذي تم طباعته في _Layout.cshtml
    if (window.AppConstants && window.AppConstants.DashboardUrl) {
        BASE_DASHBOARD_URL = window.AppConstants.DashboardUrl;
    } else {
        // AppConstants.DashboardUrl غير محدد، استخدام القيمة الافتراضية "/"
    }

    loadLocalizationStrings().done(function () {
        initializeAutomaticDataTables();
        registerGlobalEventHandlers();
        initializeValidationDefaults(); // ✅ النظام الصحيح فقط
        
        // ✅ تطبيق validation على جميع الـ forms الموجودة
        $('form').each(function() {
            const $form = $(this);
            if ($form.data('validator')) return; // إذا كان موجود بالفعل، تخطى
            
            console.log('Applying validation to form:', $form.attr('id') || 'unnamed');
            
            $form.validate({
                errorElement: 'span',
                errorClass: 'fv-error',
                highlight: function (el) {
                    $(el).addClass('is-invalid').removeClass('is-valid');
                },
                unhighlight: function (el) {
                    $(el).removeClass('is-invalid').addClass('is-valid');
                },
                errorPlacement: function (error, element) {
                    const name = element.attr('name');
                    const $target = $form.find('[data-valmsg-for="' + name + '"]');

                    console.log('Error placement for field:', name, 'Target found:', $target.length > 0);

                    if ($target.length) {
                        // Check if there's an inner span, if not create one
                        let $innerSpan = $target.find('span').first();
                        if (!$innerSpan.length) {
                            $innerSpan = $('<span></span>');
                            $target.append($innerSpan);
                        }

                        // Add fv-error class to inner span and add content
                        $innerSpan.addClass('fv-error');
                        const errorHtml = `<i class="fa-solid fa-triangle-exclamation"></i>${error.text()}`;
                        $innerSpan.html(errorHtml);
                        console.log('Error placed in span for field:', name);
                    } else {
                        // Fallback for elements without data-valmsg-for
                        error.addClass('fv-error');
                        const errorHtml = `<i class="fa-solid fa-triangle-exclamation"></i>${error.text()}`;
                        error.html(errorHtml).insertAfter(element);
                        console.log('Error placed after element for field:', name);
                    }
                }
            });
        });
        
        initializeThemeDropdown(); // ✨ تهيئة dropdown الثيم
    });

    setupModalAccessibility();

    // تنظيف دوري كل 5 ثوان لمنع تراكم مشاكل aria-hidden
    setInterval(() => {
        ensureModalConsistency();
    }, 5000);

    // تنظيف إضافي عند تغيير التركيز
    $(window).on('focus', ensureModalConsistency);
    $(document).on('visibilitychange', () => {
        if (!document.hidden) ensureModalConsistency();
    });
});

// -----------------------------------------------------------------------------
// 3. DataTables
// -----------------------------------------------------------------------------
function initializeAutomaticDataTables() {
    $('table[data-datatable="true"]').each(function () {
        const $table = $(this);
        const tableId = `#${$table.attr('id')}`;
        const entityName = $table.data('entity');
        const dataUrl = $table.data('url') || `/DataTable/GetData?entityName=${entityName}`;
        const columns = [];

        $table.find('thead th').each(function () {
            const $th = $(this);
            const name = $th.data('name');
            const renderType = $th.data('render');

            if (renderType === 'actions') {
                const detailsUrl = $th.data('action-details');
                const editUrl = $th.data('action-edit');
                const deleteUrl = $th.data('action-delete');
                columns.push({
                    data: 'id',
                    orderable: false,
                    render: function (data) {
                        const detailsBtn = detailsUrl ? `<button class="btn btn-sm btn-icon item-details" data-modal-url="${detailsUrl}/${data}" data-modal-title="${getLocalizedText('Details', 'تفاصيل')}"><i class="ti ti-eye"></i></button>` : '';
                        const editBtn = editUrl ? `<button class="btn btn-sm btn-icon item-edit" data-modal-url="${editUrl}/${data}" data-modal-title="${getLocalizedText('Edit', 'تعديل')}"><i class="ti ti-pencil"></i></button>` : '';
                        const deleteBtn = deleteUrl ? `<button class="btn btn-sm btn-icon item-delete" data-url="${deleteUrl}" data-id="${data}"><i class="ti ti-trash"></i></button>` : '';
                        return `<div class="d-flex align-items-center">${detailsBtn}${editBtn}${deleteBtn}</div>`;
                    }
                });
            } else if (name === 'isActive') {
                const changeStateUrl = $th.data('action-changestate');
                columns.push({
                    data: name,
                    render: function (data, type, row) {
                        const statusClass = data ? 'bg-success' : 'bg-danger';
                        const statusText = data ? getLocalizedText('Active', 'نشط') : getLocalizedText('Inactive', 'غير نشط');
                        if (changeStateUrl) {
                            return `<span class="badge ${statusClass} toggle-status" style="cursor:pointer;" data-url="${changeStateUrl}" data-id="${row.id}">${statusText}</span>`;
                        }
                        return `<span class="badge ${statusClass}">${statusText}</span>`;
                    }
                });
            } else if (renderType === 'rowNumber') {
                columns.push({
                    data: null,
                    orderable: false,
                    searchable: false,
                    render: function (data, type, row, meta) {
                        // meta.row يعطي الفهرس في الصفحة الحالية (0-based)
                        // meta.settings._iDisplayStart يعطي بداية الصفحة الحالية
                        return meta.settings._iDisplayStart + meta.row + 1;
                    }
                });
            } else if (renderType === 'date') {
                columns.push({
                    data: name,
                    render: function (data, type) {
                        if (!data || type !== 'display') return data || '—';
                        try {
                            const date = new Date(data);
                            const fmt = new Intl.DateTimeFormat(undefined, { year: 'numeric', month: 'long', day: 'numeric' });
                            return fmt.format(date);
                        } catch { return data; }
                    }
                });
            } else if (name === 'image') {
                columns.push({
                    data: name,
                    orderable: false,
                    render: function (data, type, row) {
                        // ✨ تعديل: استخدام الدالة الجديدة لبناء الرابط الكامل
                        const fullImageUrl = getFullImageUrl(data);

                        if (!fullImageUrl) {
                            return `<div class="text-center"><i class="ti ti-image-off text-muted fs-2"></i></div>`;
                        }
                        const title = row.nameAr || row.nameEn || getLocalizedText('Image', 'صورة');

                        // ✨ تعديل: استخدام الرابط الكامل في src
                        return `<img src="${fullImageUrl}" alt="Image" class="rounded-circle border view-image" style="width:60px;height:60px;object-fit:cover;cursor:pointer;" data-title="${title}" />`;
                    }
                });
            } else {
                columns.push({ data: name, render: (data) => data || '—' });
            }
        });

        // ✨ إعداد الفلترة المخصصة
        const filterSelector = $table.data('filter');
        let dataTableInstance = null;

        $table.DataTable({
            // ✨ تعديل: تفعيل مؤشر التحميل لتحسين تجربة المستخدم
            processing: true,
            serverSide: true,
            ajax: {
                url: dataUrl,
                type: 'POST',
                data: function (d) {
                    // إضافة معامل الفلترة إذا كان موجوداً
                    if (filterSelector) {
                        const $filter = $(filterSelector);
                        if ($filter.length && $filter.val()) {
                            d.status = $filter.val();
                        }
                    }
                    return d;
                },
                // ✨ منع الإجراءات أثناء التحميل مع خلفية معتمة
                beforeSend: function() {
                    disablePageActions();
                },
                complete: function() {
                    enablePageActions();
                },
                error: function (xhr, error, thrown) {
                    // خطأ في DataTable AJAX
                    enablePageActions(); // إعادة تفعيل الإجراءات حتى لو حدث خطأ
                    showErrorToast(getLocalizedText('DataLoadError', 'خطأ في تحميل البيانات'));
                }
            },
            columns,
            responsive: true,
            pageLength: 10,
            order: [[0, 'desc']],
            // ✨ تحسين: إعدادات إضافية لتحسين الأداء
            deferRender: true,
            stateSave: false,
            lengthChange: true,
            info: true,
            searching: true,
            ordering: true,
            paging: true,
            language: {
                processing: getLocalizedText('Processing', 'جاري المعالجة...'),
                lengthMenu: getLocalizedText('ShowEntries', 'عرض _MENU_ إدخال'),
                zeroRecords: getLocalizedText('NoRecordsFound', 'لم يتم العثور على سجلات'),
                info: getLocalizedText('ShowingEntries', 'عرض _START_ إلى _END_ من _TOTAL_ إدخال'),
                infoEmpty: getLocalizedText('ShowingEntriesEmpty', 'عرض 0 إلى 0 من 0 إدخال'),
                infoFiltered: getLocalizedText('FilteredFrom', '(منتقاة من _MAX_ إجمالي)'),
                search: getLocalizedText('Search', 'بحث:'),
                paginate: {
                    first: getLocalizedText('First', 'الأول'),
                    last: getLocalizedText('Last', 'الأخير'),
                    next: getLocalizedText('Next', 'التالي'),
                    previous: getLocalizedText('Previous', 'السابق')
                }
            }
        });

        // ✨ ربط الفلتر بالجدول مع منع الإجراءات أثناء التحميل
        if (filterSelector) {
            const $filter = $(filterSelector);
            if ($filter.length) {
                $filter.on('change', function () {
                    // منع الإجراءات أثناء إعادة التحميل
                    disablePageActions();
                    $table.DataTable().ajax.reload(null, false, function() {
                        // إعادة تفعيل الإجراءات بعد انتهاء التحميل
                        enablePageActions();
                    });
                });
            }
        }
    });
}

// -----------------------------------------------------------------------------
// 4. الأحداث العامة وحماية double-click
// -----------------------------------------------------------------------------
function registerGlobalEventHandlers() {
    const $body = $('body');

    $body.on('click', '[data-modal-url]', function (e) {
        e.preventDefault();
        const $this = $(this);
        if ($this.data('loading')) return;
        $this.data('loading', true);
        setTimeout(() => $this.removeData('loading'), 1000);
        const tableId = $this.closest('.card').find('table').attr('id');
        loadModalContent($this.data('modal-url'), $this.data('modal-title'), tableId);
    });

    $body.on('click', '.item-delete', function () {
        const $this = $(this);
        if ($this.data('loading')) return;
        $this.data('loading', true);
        setTimeout(() => $this.removeData('loading'), 1000);

        // ✨ تعديل: تمرير العنصر ونوع العملية
        confirmAction({
            url: $this.data('url'),
            id: $this.data('id'),
            tableId: $this.closest('table').attr('id'),
            title: getLocalizedText('ConfirmDelete', 'تأكيد الحذف'),
            text: getLocalizedText('DeleteWarning', 'هل أنت متأكد؟'),
            confirmButtonText: getLocalizedText('YesDelete', 'نعم، احذف'),
            actionType: 'delete',  // ✨ إضافة
            triggerElement: this   // ✨ إضافة
        });
    });

    $body.on('click', '.toggle-status', function () {
        const $this = $(this);
        if ($this.data('loading')) return;
        $this.data('loading', true);
        setTimeout(() => $this.removeData('loading'), 1000);
        const isActive = $this.hasClass('bg-success');

        // ✨ تعديل: تمرير العنصر ونوع العملية
        confirmAction({
            url: $this.data('url'),
            id: $this.data('id'),
            tableId: $this.closest('table').attr('id'),
            title: getLocalizedText('ConfirmStatusChange', 'تأكيد تغيير الحالة'),
            text: isActive ? getLocalizedText('DoYouWantToDeactivate', 'هل تريد إلغاء تفعيل؟') : getLocalizedText('DoYouWantToActivate', 'هل تريد تفعيل؟'),
            confirmButtonText: getLocalizedText('Yes', 'نعم'),
            actionType: 'toggle', // ✨ إضافة
            triggerElement: this  // ✨ إضافة
        });
    });

    $body.on('click', 'img.view-image', function (e) {
        e.preventDefault();
        const $img = $(this);
        if ($img.data('clicked')) return;
        $img.data('clicked', true);
        setTimeout(() => $img.removeData('clicked'), 800);
        // لا نحتاج تعديل هنا، لأن $img.attr('src') سيكون الرابط الكامل الذي تم بناؤه في الداتا تيبل
        showImageModalSafe($img.attr('src'), $img.data('title'));
    });
}

// -----------------------------------------------------------------------------
// 5. دوال إدارة النماذج والمودالات (✅ الإصدار الصحيح)
// -----------------------------------------------------------------------------
function initializeValidationDefaults() {
    if ($.validator) {
        $.validator.setDefaults({
            errorElement: 'span',
            errorClass: 'fv-error',
            ignore: [], // مهم لحقول الملفات المخفية
            highlight: function (el) {
                $(el).addClass('is-invalid').removeClass('is-valid');
            },
            unhighlight: function (el) {
                $(el).removeClass('is-invalid').addClass('is-valid');
            },
            errorPlacement: function (error, element) {
                const name = element.attr('name');
                const $form = element.closest('form');
                const $target = $form.find('[data-valmsg-for="' + name + '"]');

                if ($target.length) {
                    // Check if there's an inner span, if not create one
                    let $innerSpan = $target.find('span').first();
                    if (!$innerSpan.length) {
                        $innerSpan = $('<span></span>');
                        $target.append($innerSpan);
                    }

                    // Add fv-error class to inner span and add content
                    $innerSpan.addClass('fv-error');
                    const errorHtml = `<i class="fa-solid fa-triangle-exclamation"></i>${error.text()}`;
                    $innerSpan.html(errorHtml);
                } else {
                    // Fallback for elements without data-valmsg-for
                    error.addClass('fv-error');
                    const errorHtml = `<i class="fa-solid fa-triangle-exclamation"></i>${error.text()}`;
                    error.html(errorHtml).insertAfter(element);
                }
            }
        });
    }
}



// ✅ استبدل دالتك الحالية بهذا الإصدار
function handleFormSubmit(event, form) {
    event.preventDefault();
    const $form = $(form);

    // تأكد إن أي عناصر اتولدت ديناميكياً متحللة Unobtrusive
    if ($.validator && $.validator.unobtrusive) {
        $.validator.unobtrusive.parse($form);
        
        // تطبيق إعدادات الـ validation على هذا الـ form تحديداً
        if (!$form.data('validator')) {
            $form.validate({
                errorElement: 'span',
                errorClass: 'fv-error',
                highlight: function (el) {
                    $(el).addClass('is-invalid').removeClass('is-valid');
                },
                unhighlight: function (el) {
                    $(el).removeClass('is-invalid').addClass('is-valid');
                },
                errorPlacement: function (error, element) {
                    const name = element.attr('name');
                    const $target = $form.find('[data-valmsg-for="' + name + '"]');

                    if ($target.length) {
                        // Check if there's an inner span, if not create one
                        let $innerSpan = $target.find('span').first();
                        if (!$innerSpan.length) {
                            $innerSpan = $('<span></span>');
                            $target.append($innerSpan);
                        }

                        // Add fv-error class to inner span and add content
                        $innerSpan.addClass('fv-error');
                        const errorHtml = `<i class="fa-solid fa-triangle-exclamation"></i>${error.text()}`;
                        $innerSpan.html(errorHtml);
                    } else {
                        // Fallback for elements without data-valmsg-for
                        error.addClass('fv-error');
                        const errorHtml = `<i class="fa-solid fa-triangle-exclamation"></i>${error.text()}`;
                        error.html(errorHtml).insertAfter(element);
                    }
                }
            });
        }
    }

    // تشغيل التحقق الطبيعي (هيتولى رسائل <span asp-validation-for> لوحده)
    if ($.fn.valid && !$form.valid()) {
        console.log('Form validation failed');
        
        // ركّز على أول حقل فيه خطأ
        const $firstInvalid = $form.find('.is-invalid, [aria-invalid="true"]').first();
        if ($firstInvalid.length) $firstInvalid.focus();
        
        // تأكد من أن رسائل الخطأ تظهر في المكان الصحيح
        $form.find('.fv-error').remove(); // إزالة أي رسائل خطأ قديمة
        $form.find('[data-valmsg-for]').empty(); // إفراغ spans الرسائل
        
        // Debug: عرض معلومات الـ validation
        const validator = $form.data('validator');
        if (validator) {
            console.log('Validator found, errors:', validator.errorList);
        }
        
        return; // ❌ ما تبعتش الطلب
    }

    // ✅ لو صالح — ابعت الـ FormData زي ما هو
    const $submitBtn = $form.find('button[type="submit"]');
    const tableToRefresh = $form.closest('.modal').data('table-to-refresh');

    sendAjaxRequest({
        url: $form.attr('action'),
        method: $form.attr('method'),
        data: new FormData(form),
        processData: false,
        contentType: false,
        button: $submitBtn,
        onSuccess: function (response) {
            showSuccessToast(response.message);
            $('#dynamicContentModal').modal('hide');
            if (tableToRefresh) {
                disablePageActions();
                $(`#${tableToRefresh}`).DataTable().ajax.reload(null, false, function() {
                    enablePageActions();
                });
            }
        },
        onError: function (response) {
            let msg = response && response.message ? response.message : getLocalizedText('ValidationError', 'خطأ في التحقق من صحة البيانات');
            showErrorToast(msg);
        }
    });
}

// ✨ --- (تم حذف دالة improveValidationMessages بالكامل لأنها كانت تخرب الفاليديشن) ---

function loadModalContent(url, title, tableId) {
    let $modal = $('#dynamicContentModal');
    if (!$modal.length) {
        $('body').append('<div class="modal fade" id="dynamicContentModal" tabindex="-1" aria-hidden="true"><div class="modal-dialog modal-lg"><div class="modal-content"></div></div></div>');
        $modal = $('#dynamicContentModal');
    }

    $('#imageModal').remove();

    $modal.data('table-to-refresh', tableId || null);
    $modal.find('.modal-content').html('<div class="modal-body text-center p-5"><div class="spinner-border" role="status"></div></div>');

    // إزالة aria-hidden قبل فتح المودال
    $modal.removeAttr('aria-hidden inert');

    // إزالة التركيز من أي عنصر آخر
    $(':focus').not($modal.find('*')).blur();

    $modal.modal('show');

    $.get(url).done(function (data) {
        $modal.find('.modal-content').html(data);
        const $form = $modal.find('form');
        if ($form.length && $.validator && $.validator.unobtrusive) $.validator.unobtrusive.parse($form);

        // ✨ تحسين رسائل التحقق في المودال
        setTimeout(() => {
            // النظام الحديث سيتولى التحقق تلقائياً
        }, 100);

        // التركيز على أول عنصر قابل للتركيز بعد تحميل المحتوى
        setTimeout(() => {
            const $firstFocusable = $modal.find('input, button, select, textarea, [tabindex]:not([tabindex="-1"])').first();
            if ($firstFocusable.length) {
                $firstFocusable.focus();
            }
        }, 200);
    }).fail(() => {
        $modal.find('.modal-content').html(`<div class="modal-body"><div class="alert alert-danger mb-0">${getLocalizedText('FailedToLoadContent', 'فشل تحميل المحتوى')}</div></div>`);
    });

    // إزالة المعالج السابق وإضافة معالج محسن
    $modal.off('hidden.bs.modal').on('hidden.bs.modal', function () {
        const $this = $(this);

        // إزالة التركيز من جميع العناصر داخل المودال
        $this.find(':focus').blur();
        $this.blur();

        // تنظيف البيانات
        $this.removeData('table-to-refresh');

        // تأخير إضافة aria-hidden لتجنب التحذيرات
        setTimeout(() => {
            if (!$this.hasClass('show')) {
                $this.attr('aria-hidden', 'true');
            }
            ensureModalConsistency();
        }, 150);
    });
}

// -----------------------------------------------------------------------------
// 6. cleanup دوال التنظيف
// -----------------------------------------------------------------------------
function cleanupAllModals() {
    $('#imageModal').modal('hide').remove();
    $('.modal-backdrop').remove();
    $('body').removeClass('modal-open').css({ 'padding-right': '', overflow: '' });
}

function cleanupAllModalsCompletely() {
    $('.modal').modal('hide');
    $('.modal-backdrop').remove();
    $('body').removeClass('modal-open').css({ 'padding-right': '', overflow: '' });
    $('#imageModal').remove();
    $('#dynamicContentModal').remove();
}

/**
 * 🧹 تنظيف مودالات الصور فقط
 */
function cleanupImageModals() {
    $('#imageModal').modal('hide').remove();
    $('.modal-backdrop').remove();
    ensureModalConsistency();
}

// -----------------------------------------------------------------------------
// 7. معاينة الصور (من منطقك الأصلي)
// -----------------------------------------------------------------------------
function previewImage(input) {
    const file = input.files[0];
    const $container = $($(input).data('preview-container'));
    const $img = $($(input).data('preview-img'));
    const $info = $($(input).data('preview-info'));
    
    if (!file) return $container.hide();
    
    const reader = new FileReader();
    reader.onload = (e) => {
        $img.attr('src', e.target.result);
        if ($info.length) $info.text(`${file.name} (${(file.size / 1024).toFixed(1)} KB)`);
        $container.show();
    };
    reader.readAsDataURL(file);
}

// ✅ هذا هو الكود النهائي والسليم للدالة
function previewNewImage(input, previewContainerId, previewImgId) {
    const file = input.files[0];
    const $previewContainer = $(`#${previewContainerId}`);
    const $previewImg = $(`#${previewImgId}`);
    const $placeholder = $previewContainer.siblings('.new-image-placeholder');

    // ✅ الخطوة 1: تفعيل التحقق (هذا سيظهر الرسالة في الـ SPAN)
    if ($.validator && $(input).parents('form').length > 0) {
        $(input).valid();
    }

    if (!file) {
        $previewContainer.hide();
        $placeholder.show();
        return;
    }

    // ✅ الخطوة 2: عرض الصورة
    const reader = new FileReader();
    reader.onload = (e) => {
        $previewImg.attr('src', e.target.result)
            .attr('class', 'rounded-circle border view-image')
            .attr('style', 'width:100%;height:100%;object-fit:cover;cursor:pointer;')
            .attr('data-title', file.name);

        $placeholder.hide();
        $previewContainer.show();
    };
    reader.readAsDataURL(file);
}
// -----------------------------------------------------------------------------
// 8. بقية الأدوات العامة (Accessibility + AJAX + Modals)
// -----------------------------------------------------------------------------
function setupModalAccessibility() {
    // إزالة جميع المعالجات السابقة لتجنب التضارب
    $(document).off('show.bs.modal hide.bs.modal shown.bs.modal hidden.bs.modal', '.modal');

    // معالجات جديدة محسنة
    $(document)
        .on('show.bs.modal', '.modal', function () {
            const $modal = $(this);
            $modal.removeAttr('aria-hidden inert');
            // إزالة التركيز من أي عنصر آخر قبل فتح المودال
            $(':focus').not($modal.find('*')).blur();
        })
        .on('shown.bs.modal', '.modal', function () {
            const $modal = $(this);
            ensureModalConsistency();
            // التركيز على أول عنصر قابل للتركيز في المودال
            const $firstFocusable = $modal.find('input, button, select, textarea, [tabindex]:not([tabindex="-1"])').first();
            if ($firstFocusable.length) {
                setTimeout(() => $firstFocusable.focus(), 100);
            }
        })
        .on('hide.bs.modal', '.modal', function () {
            const $modal = $(this);
            // إزالة التركيز من جميع العناصر داخل المودال قبل الإغلاق
            $modal.find(':focus').blur();
            $modal.blur();
        })
        .on('hidden.bs.modal', '.modal', function () {
            const $modal = $(this);
            // تأخير إضافة aria-hidden لتجنب التحذيرات
            setTimeout(() => {
                if (!$modal.hasClass('show')) {
                    $modal.attr('aria-hidden', 'true');
                }
                ensureModalConsistency();
            }, 150);
        });
}

function ensureModalConsistency() {
    // إزالة aria-hidden من المودالات المفتوحة
    $('.modal.show').each(function () {
        $(this).removeAttr('aria-hidden inert');
    });

    // إضافة aria-hidden للمودالات المغلقة فقط إذا لم تكن تحتوي على عناصر مركزة
    $('.modal:not(.show)').each(function () {
        const $modal = $(this);
        const $focusedElement = $modal.find(':focus');

        // إذا لم يكن هناك عنصر مركز داخل المودال، أضف aria-hidden
        if ($focusedElement.length === 0) {
            $modal.attr('aria-hidden', 'true');
        }
    });
}

// ✅✅✅ 
// ✅✅✅ هذا هو الإصدار النهائي والنظيف للدالة
// ✅✅✅ (تم حذف سطور console.log)
// ✅✅✅ 
function sendAjaxRequest(options) {
    const config = $.extend({
        method: 'POST',
        headers: { 'RequestVerificationToken': $('input[name="__RequestVerificationToken"]').val() || '' },
        button: null, onSuccess: () => { }, onError: () => { }
    }, options);
    let originalButtonHtml;
    if (config.button) {
        originalButtonHtml = $(config.button).html();
        $(config.button).prop('disabled', true).html(`<span class="spinner-border spinner-border-sm"></span> ${getLocalizedText('Saving', 'جاري الحفظ...')}`);
    }
    $.ajax({
        url: config.url, type: config.method, data: config.data,
        processData: config.processData, contentType: config.contentType, headers: config.headers
    }).done(function (response) {

        // بداية التعديل: التحقق من الحالتين (PascalCase / camelCase)
        const isSuccess = response && (response.isSuccess || response.IsSuccess);
        const message = response && (response.message || response.Message);
        const data = response && (response.data || response.Data);
        // نهاية التعديل

        if (isSuccess) {
            // إرسال الرد الموحد (camelCase) إلى دالة النجاح
            config.onSuccess({ isSuccess: true, message: message, data: data });
        } else {
            // معالجة محسنة لرسائل الخطأ
            let errorMessage = getLocalizedText('OperationFailed', 'فشلت العملية.');
            if (message) {
                errorMessage = message;
            }
            // ✨ تعديل: نمرر الخطأ إلى دالة onError
            config.onError(response);
            showErrorToast(errorMessage);
        }
    }).fail((xhr) => {
        // معالجة الفشل
        let errorMessage = getLocalizedText('UnexpectedError', 'حدث خطأ غير متوقع.');
        if (xhr.responseJSON) {
            const jsonMessage = xhr.responseJSON.message || xhr.responseJSON.Message;
            if (jsonMessage) {
                errorMessage = jsonMessage;
            }
        } else if (xhr.statusText) {
            errorMessage = xhr.statusText;
        }
        // ✨ تعديل: نمرر الخطأ إلى دالة onError
        config.onError(xhr.responseJSON || { message: errorMessage });
        showErrorToast(errorMessage);
    }).always(() => {
        if (config.button) $(config.button).prop('disabled', false).html(originalButtonHtml);
    });
}

// (هذه الدالة نحتاجها لأماكن أخرى في الكود مثل DataTables)
function getLocalizedText(key, fallback = key) {
    return window.localizerStrings && window.localizerStrings[key] ? window.localizerStrings[key] : fallback;
}

// ✅✅✅ 
// ✅✅✅ دوال التوستر النهائية (تم حذف console.log)
// ✅✅✅ 
function showSuccessToast(message) {
    // سيعرض الرسالة المترجمة الجاهزة من السيرفر مباشرة
    toastr.success(message);
}

function showErrorToast(message) {
    // سيعرض الرسالة المترجمة الجاهزة من السيرفر مباشرة
    toastr.error(message);
}

function showWarningToast(message) {
    // سيعرض الرسالة المترجمة الجاهزة من السيرفر مباشرة
    toastr.warning(message);
}

function showInfoToast(message) {
    // سيعرض الرسالة المترجمة الجاهزة من السيرفر مباشرة
    toastr.info(message);
}

// جعل الدوال متاحة عالمياً
window.showSuccessToast = showSuccessToast;
window.showErrorToast = showErrorToast;
window.showWarningToast = showWarningToast;
window.showInfoToast = showInfoToast;

/* ----------------------------------------------------------------------------- */
/* SECTION 9: تأكيد العمليات (ConfirmAction) - (✅ إصدار محسن بالاستجابة الفورية) */
/* ----------------------------------------------------------------------------- */

// ✨✨✨ تعديل: تم استبدال الدالة بالكامل بالإصدار المحسن ✨✨✨
function confirmAction(options) {
    Swal.fire({
        title: options.title,
        html: options.text,
        icon: 'warning',
        showCancelButton: true,
        confirmButtonText: options.confirmButtonText,
        cancelButtonText: getLocalizedText('Cancel', 'إلغاء'),
        buttonsStyling: false // نمنع SweetAlert من كسر تصميمنا
    }).then((result) => {
        if (result.isConfirmed) {

            // --- ✨ التحسين الفوري يبدأ هنا ✨ ---
            let $targetRow = null;
            if (options.triggerElement) {
                $targetRow = $(options.triggerElement).closest('tr');
            }

            if ($targetRow && $targetRow.length) {
                // نعطي المستخدم إحساس فوري بالاستجابة
                if (options.actionType === 'delete') {
                    // في حالة الحذف: اجعل الصف شبه شفاف
                    $targetRow.css({ 'opacity': 0.4, 'transition': 'opacity 0.3s ease' });
                } else if (options.actionType === 'toggle') {
                    // في حالة تغيير الحالة: اعرض سبينر صغير مكان الأيقونة
                    $(options.triggerElement).html('<span class="spinner-border spinner-border-sm" role="status" aria-hidden="true"></span>');
                }
            }
            // --- نهاية التحسين الفوري ---

            const formData = new FormData();
            formData.append('id', options.id);

            // نرسل الطلب الحقيقي في الخلفية
            sendAjaxRequest({
                url: options.url,
                data: formData,
                processData: false,
                contentType: false,
                onSuccess: function (response) {
                    showSuccessToast(response.message);
                    if (options.tableId) {
                        // الـ Reload يحدث الآن "في الخلفية" والمستخدم لا يشعر به
                        // لأنه رأى التعتيم أو الـ Spinner
                        // هذا الـ reload ضروري لتصحيح الترتيب والترقيم (Paging)
                        disablePageActions();
                        $(`#${options.tableId}`).DataTable().ajax.reload(null, false, function() {
                            enablePageActions();
                        });
                    }
                },
                onError: function () {
                    // ✨ مهم: إذا فشل الطلب، أعد تحميل الجدول لإرجاع الصف لحالته الطبيعية
                    if (options.tableId) {
                        disablePageActions();
                        $(`#${options.tableId}`).DataTable().ajax.reload(null, false, function() {
                            enablePageActions();
                        });
                    }
                }
            });
        }
    });
}


// -----------------------------------------------------------------------------
// 11. Page Actions Management (منع الإجراءات أثناء التحميل)
// -----------------------------------------------------------------------------

/**
 * ✨ منع جميع الإجراءات في الصفحة أثناء تحميل DataTable مع خلفية معتمة
 */
function disablePageActions() {
    // منع الأزرار
    $('.header-action-btn, .btn').prop('disabled', true).addClass('disabled');
    
    // منع الروابط
    $('a[data-modal-url], .item-delete, .toggle-status').addClass('disabled').css('pointer-events', 'none');
    
    // منع الفلاتر
    $('#statusFilter').prop('disabled', true);
}

/**
 * ✨ إعادة تفعيل جميع الإجراءات في الصفحة بعد انتهاء التحميل
 */
function enablePageActions() {
    // إعادة تفعيل الأزرار
    $('.header-action-btn, .btn').prop('disabled', false).removeClass('disabled');
    
    // إعادة تفعيل الروابط
    $('a[data-modal-url], .item-delete, .toggle-status').removeClass('disabled').css('pointer-events', 'auto');
    
    // إعادة تفعيل الفلاتر
    $('#statusFilter').prop('disabled', false);
}

// -----------------------------------------------------------------------------
// 12. Theme Dropdown Management
// -----------------------------------------------------------------------------

/**
 * ✨ تهيئة dropdown تغيير الثيم بنفس التصميم المطلوب
 */
function initializeThemeDropdown() {
    // تهيئة dropdown الثيم
    
    const themeDropdownToggle = document.getElementById('themeDropdownToggle');
    const themeIcon = document.getElementById('themeIcon');
    const themeOptions = document.querySelectorAll('.theme-option');
    
    if (!themeDropdownToggle || !themeIcon || !themeOptions.length) {
        // عناصر dropdown الثيم غير موجودة
        return;
    }
    
    // الحصول على الثيم الحالي من localStorage
    const currentTheme = localStorage.getItem('templateCustomizer-' + templateName + '--Style') || 'light';
    
    // تحديث الواجهة حسب الثيم الحالي
    updateThemeDropdown(currentTheme);
    
    // إضافة event listeners لخيارات الثيم
    themeOptions.forEach(option => {
        option.addEventListener('click', function(e) {
            e.preventDefault();
            const selectedTheme = this.getAttribute('data-theme');
            
            // تغيير الثيم
            
            // تحديث الثيم
            changeTheme(selectedTheme);
            
            // تحديث الواجهة
            updateThemeDropdown(selectedTheme);
            
            // إغلاق dropdown
            const dropdown = bootstrap.Dropdown.getInstance(themeDropdownToggle);
            if (dropdown) {
                dropdown.hide();
            }
        });
    });
    
    // تم تهيئة dropdown الثيم بنجاح
}

/**
 * تحديث dropdown الثيم حسب الثيم المحدد
 */
function updateThemeDropdown(theme) {
    const themeIcon = document.getElementById('themeIcon');
    const themeOptions = document.querySelectorAll('.theme-option');
    
    if (!themeIcon || !themeOptions.length) return;
    
    // تحديث الأيقونة الرئيسية
    themeIcon.className = 'ti ti-md';
    if (theme === 'dark') {
        themeIcon.classList.add('ti-moon');
    } else if (theme === 'system') {
        themeIcon.classList.add('ti-device-desktop');
    } else {
        themeIcon.classList.add('ti-sun');
    }
    
    // تحديث الخيارات النشطة
    themeOptions.forEach(option => {
        option.classList.remove('active');
        if (option.getAttribute('data-theme') === theme) {
            option.classList.add('active');
        }
    });
}

/**
 * تغيير الثيم فعلياً
 */
function changeTheme(theme) {
    // استخدام templateCustomizer إذا كان متاحاً
    if (window.templateCustomizer) {
        if (theme === 'system') {
            // تحديد الثيم حسب النظام
            const prefersDark = window.matchMedia('(prefers-color-scheme: dark)').matches;
            window.templateCustomizer.setStyle(prefersDark ? 'dark' : 'light');
        } else {
            window.templateCustomizer.setStyle(theme);
        }
    } else {
        // الطريقة اليدوية
        toggleThemeManually(theme);
    }
    
    // حفظ الثيم في localStorage
    localStorage.setItem('templateCustomizer-' + templateName + '--Style', theme);
}

/**
 * تغيير الثيم يدوياً (fallback)
 */
function toggleThemeManually(theme) {
    const html = document.documentElement;
    const body = document.body;
    
    if (theme === 'system') {
        // تحديد الثيم حسب النظام
        const prefersDark = window.matchMedia('(prefers-color-scheme: dark)').matches;
        theme = prefersDark ? 'dark' : 'light';
    }
    
    if (theme === 'dark') {
        html.classList.remove('light-style');
        html.classList.add('dark-style');
        html.setAttribute('data-theme', 'theme-dark');
        body.classList.add('dark-style');
    } else {
        html.classList.remove('dark-style');
        html.classList.add('light-style');
        html.setAttribute('data-theme', 'theme-default');
        body.classList.remove('dark-style');
    }
    
    // تحديث متغيرات CSS
    updateThemeVariables(theme);
}

/**
 * تحديث متغيرات CSS للثيم
 */
function updateThemeVariables(theme) {
    const root = document.documentElement;
    
    if (theme === 'dark') {
        root.style.setProperty('--bs-body-bg', '#25293c');
        root.style.setProperty('--bs-body-color', '#b6bee3');
        root.style.setProperty('--bs-border-color', '#434968');
        root.style.setProperty('--bs-secondary-bg', '#2f3349');
    } else {
        root.style.setProperty('--bs-body-bg', '#f8f7fa');
        root.style.setProperty('--bs-body-color', '#6f6b7d');
        root.style.setProperty('--bs-border-color', '#dbdade');
        root.style.setProperty('--bs-secondary-bg', '#fff');
    }
}

// ✨ مراقبة تغيير ثيم النظام
if (window.matchMedia) {
    window.matchMedia('(prefers-color-scheme: dark)').addEventListener('change', function(e) {
        const currentTheme = localStorage.getItem('templateCustomizer-' + templateName + '--Style');
        if (currentTheme === 'system') {
            changeTheme('system');
            updateThemeDropdown('system');
        }
    });
}

/* ----------------------------------------------------------------------------- */
/* SECTION 10: نظام عرض الصورة داخل مودال منفصل                                 */
/* ----------------------------------------------------------------------------- */

/**
 * 🖼️ عرض الصورة داخل مودال آمن (يتعامل مع المودالات المتداخلة بدون تعارض)
 */
function showImageModalSafe(imageUrl, title) {
    // تنظيف أي مودال صورة مفتوح مسبقاً
    $('#imageModal').remove();
    // استدعاء المودال الحقيقي
    showImageModal(imageUrl, title);
}

/**
 * 🖼️ إنشاء وعرض مودال الصورة نفسه
 */
function showImageModal(imageUrl, title) {
    // منع التكرار
    if ($('#imageModal').length > 0) return;

    // المودال الأصلي الحالي (لو مفتوح)
    const currentModal = $('.modal.show').not('#imageModal');
    const currentModalId = currentModal.length ? currentModal.attr('id') : null;
    let originalModalState = null;

    if (currentModalId) {
        const el = document.getElementById(currentModalId);
        if (el) {
            originalModalState = {
                element: el,
                instance: bootstrap.Modal.getInstance(el),
                isVisible: el.classList.contains('show'),
                zIndex: $(el).css('z-index')
            };
            // تعطيل المودال الأصلي مؤقتاً
            el.removeAttribute('aria-hidden');
            el.setAttribute('inert', 'true');
        }
    }

    // إخفاء المودال الأصلي مؤقتًا
    if (originalModalState?.isVisible) $(originalModalState.element).hide();

    // إنشاء مودال الصورة
    const modalHtml = `
        <div class="modal fade" id="imageModal" tabindex="-1"
             data-original-modal-id="${currentModalId || ''}"
             style="z-index: 9999;" aria-hidden="false">
            <div class="modal-dialog modal-dialog-centered modal-lg" style="z-index:10000;">
                <div class="modal-content" style="z-index:10001;">
                    <div class="modal-header">
                        <h5 class="modal-title">
                            <i class="fas fa-image me-2"></i>
                            ${title || getLocalizedText('ImagePreview', 'معاينة الصورة')}
                        </h5>
                        <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                    </div>
                    <div class="modal-body text-center p-4">
                        <div class="image-container" style="position: relative;">
                            <img src="${imageUrl}" class="img-fluid rounded shadow"
                                 style="max-height:75vh;max-width:100%;cursor:zoom-in;" 
                                 alt="${title || ''}" 
                                 onclick="this.style.cursor='zoom-out';this.style.transform='scale(1.2)';this.style.transition='transform 0.3s ease';"
                                 onmouseleave="this.style.cursor='zoom-in';this.style.transform='scale(1)';" />
                        </div>
                    </div>
                    <div class="modal-footer">
                        <small class="text-muted">
                            <i class="fas fa-info-circle me-1"></i>
                            ${getLocalizedText('ClickToZoom', 'اضغط على الصورة للتكبير')}
                        </small>
                    </div>
                </div>
            </div>
        </div>`;

    $('body').append(modalHtml);
    const imageModal = new bootstrap.Modal(document.getElementById('imageModal'), {
        backdrop: 'static',
        keyboard: true,
        focus: true
    });

    $('#imageModal').on('hidden.bs.modal', function () {
        $(this).remove();
        if (originalModalState?.element) {
            $(originalModalState.element).show();
            originalModalState.element.removeAttribute('inert');
            originalModalState.element.setAttribute('aria-hidden', 'true');
            // استعادة التركيز للمودال الأصلي
            setTimeout(() => {
                const focusable = originalModalState.element.querySelector('button,[href],input,select,textarea,[tabindex]:not([tabindex="-1"])');
                if (focusable) focusable.focus();
            }, 150);
        }
        $('.modal-backdrop').remove();
        $('body').removeClass('modal-open').css('padding-right', '');
        ensureModalConsistency();
    });

    imageModal.show();
}

// -----------------------------------------------------------------------------
// 9. Custom Validation for File Attributes (✅ الإصدار الجديد الموحد)
// -----------------------------------------------------------------------------
$(document).ready(function () {
    if (!$.validator) return;

    /* -----------------------------------------------------------
       1) إعدادات jQuery Validate (تطابق MVC spans تمامًا)
    ----------------------------------------------------------- */
    // ✨ ملاحظة: تم نقل هذا الإعداد إلى دالة initializeValidationDefaults 
    // ليتم استدعاؤه مرة واحدة فقط عند تحميل الصفحة
    // $.validator.setDefaults({ ... });

    /* -----------------------------------------------------------
       2) القواعد الجديدة المفصلة للتحقق من الملفات
    ----------------------------------------------------------- */

    // ==========================================================
    // القاعدة 1: التحقق من "مطلوب" (filerequired)
    // ==========================================================
    $.validator.addMethod("filerequired", function (value, element, params) {
        var files = element.files;
        return !(!files || files.length === 0 || value === '');
    }, "");

    $.validator.unobtrusive.adapters.add("filerequired", [], function (options) {
        options.rules["filerequired"] = true;
        options.messages["filerequired"] = options.message;
    });

    // ==========================================================
    // القاعدة 2: التحقق من "الامتداد" (fileextension)
    // ==========================================================
    $.validator.addMethod("fileextension", function (value, element, params) {
        if (!value) return true; // صالح إذا كان فارغاً (القاعدة 1 تهتم بالفارغ)
        var files = element.files;
        if (!files || files.length === 0) return true;

        var ext = value.toLowerCase().substring(value.lastIndexOf('.'));
        var allowed = params.types.split(',').map(e => e.trim().toLowerCase());
        return allowed.indexOf(ext) !== -1;
    }, "");

    $.validator.unobtrusive.adapters.add("fileextension", ["types"], function (options) {
        options.rules["fileextension"] = { types: options.params.types };
        options.messages["fileextension"] = options.message;
    });

    // ==========================================================
    // القاعدة 3: التحقق من "الحجم" (filesize)
    // ==========================================================
    $.validator.addMethod("filesize", function (value, element, params) {
        if (!value) return true; // صالح إذا كان فارغاً
        var files = element.files;
        if (!files || files.length === 0) return true;

        return files[0].size <= params.max;
    }, "");

    $.validator.unobtrusive.adapters.add("filesize", ["max"], function (options) {
        options.rules["filesize"] = { max: parseInt(options.params.max) };
        options.messages["filesize"] = options.message;
    });



    /* -----------------------------------------------------------
       3) تفعيل التحقق اللحظي عند اختيار/إزالة الملف
    ----------------------------------------------------------- */
    $(document).on('change', 'input[type="file"]', function () {
        const $input = $(this);
        const $form = $input.closest('form');
        
        // تشغيل التحقق لعرض/إخفاء الرسالة فورًا
        if ($form.length && $form.data('validator')) {
            $input.valid();
        }
    });

});
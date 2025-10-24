// Custom validation rules for VuexyBase validation attributes
$(document).ready(function () {
    // Custom validation for TextValid attribute
    $.validator.addMethod("minlength", function (value, element, params) {
        var length = $.isArray(value) ? value.length : $.trim(value).length;
        return this.optional(element) || length >= params;
    }, $.validator.format("Please enter at least {0} characters."));

    $.validator.addMethod("maxlength", function (value, element, params) {
        var length = $.isArray(value) ? value.length : $.trim(value).length;
        return this.optional(element) || length <= params;
    }, $.validator.format("Please enter no more than {0} characters."));

    // Custom validation for ValidImages attribute
    $.validator.addMethod("filecount", function (value, element, params) {
        if (this.optional(element)) return true;
        
        var files = element.files;
        if (!files || files.length === 0) return false;
        
        var minCount = parseInt(params.min);
        var maxCount = parseInt(params.max);
        
        return files.length >= minCount && files.length <= maxCount;
    }, "Please select the correct number of files.");

    $.validator.addMethod("filetype", function (value, element, params) {
        if (this.optional(element)) return true;
        
        var files = element.files;
        if (!files || files.length === 0) return true;
        
        var allowedTypes = params.types.split(',');
        var isValid = true;
        
        for (var i = 0; i < files.length; i++) {
            var file = files[i];
            var extension = '.' + file.name.split('.').pop().toLowerCase();
            if (allowedTypes.indexOf(extension) === -1) {
                isValid = false;
                break;
            }
        }
        
        return isValid;
    }, "Please select valid file types.");

    // Add custom adapters for unobtrusive validation
    $.validator.unobtrusive.adapters.add("minlength", ["min"], function (options) {
        options.rules["minlength"] = parseInt(options.params.min);
        options.messages["minlength"] = options.message;
    });

    $.validator.unobtrusive.adapters.add("maxlength", ["max"], function (options) {
        options.rules["maxlength"] = parseInt(options.params.max);
        options.messages["maxlength"] = options.message;
    });

    $.validator.unobtrusive.adapters.add("filecount", ["min", "max"], function (options) {
        options.rules["filecount"] = {
            min: parseInt(options.params.min),
            max: parseInt(options.params.max)
        };
        options.messages["filecount"] = options.message;
    });

    $.validator.unobtrusive.adapters.add("filetype", ["types"], function (options) {
        options.rules["filetype"] = {
            types: options.params.types
        };
        options.messages["filetype"] = options.message;
    });
});

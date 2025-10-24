//Immediately Invoked Function Expression.

// w => window ,,, $ => represent JQuery

(function (w, $) {
  "use strict";

  /**
   * ServerDataTable
   * Lightweight wrapper around jQuery DataTables for server-side processing.
   *
   * Usage example (Category):
   *   ServerDataTable.init({
   *     tableSelector: '#CategoriesTable',
   *     ajaxUrl: '/CategoryJs/GetCategories',
   *     ajaxMethod: 'POST',
   *     // Attach extra fields (status filter, etc.) to the request
   *     extraData: function (d) {
   *       d.status = document.getElementById('status-filter')?.value || '';
   *     },
   *     // Map your backend JSON into DataTables-compatible shape
   *     mapResponse: function (json) {
   *       return {
   *         draw: json.pagination.draw,
   *         recordsTotal: json.pagination.recordsTotal,
   *         recordsFiltered: json.pagination.recordsFiltered,
   *         data: json.result
   *       };
   *     },
   *     // DataTables columns config (module-specific)
   *     columns: [ ... ],
   *     // Optional default order and fixed header binding
   *     order: [[0, 'asc']],
   *     fixedHeaderSelector: '#layout-navbar',
   *     // Optional lifecycle hooks
   *     onDraw: function(api) {},
   *     onInitComplete: function(api) {}
   *   });
   *
   * To reload without losing paging:
   *   ServerDataTable.reload('#CategoriesTable');
   */

  /*
   * ????? ??? ????? NavBar 
   * ???? ?????? ????? ???? ???? ??????
   */
  function getHeaderOffset(selector) {
    var $nav = selector ? $(selector) : $('#layout-navbar');
    return $nav.length ? $nav.outerHeight() : 0;
  }

  /*
   * ????????? ???? 
   * response that return from backend match response of DataTable 
   * ?? ????? ??? ??? ???????? ???
   * this method used to make right response
   */
  function defaultMapResponse(json) {
    return {
      draw: (json.pagination && json.pagination.draw) || 1,
      recordsTotal: (json.pagination && json.pagination.recordsTotal) != null ? json.pagination.recordsTotal : (json.total != null ? json.total : 0),
      recordsFiltered: (json.pagination && json.pagination.recordsFiltered) != null ? json.pagination.recordsFiltered : (json.filtered != null ? json.filtered : (json.total != null ? json.total : 0)),
      data: (json.result || json.data || [])
    };
  }

  /**
   * ???????? ???? ???? ??????? ?? DataTable 
   * call it like That  ServerDataTable.init({put here your Initlization})
   * 
   * Initialize a server-side DataTable
   * @param {Object} opts - configuration that we init it in any Module
   * @param {string} opts.tableSelector - CSS selector for the table element represnt table name
   * @param {string} opts.ajaxUrl - backend endpoint URL
   * @param {string} [opts.ajaxMethod='POST'] - HTTP method
   * @param {Function} [opts.extraData] - function(data) to append fields to request such as filter
   * @param {Function} [opts.mapResponse] - function(json) -> {draw,recordsTotal,recordsFiltered,data}
   * @param {Array} [opts.columns=[]] - DataTables columns config
   * @param {Array} [opts.order=[[0,'asc']]] - default ordering
   * @param {boolean} [opts.fixedHeader=true] - enable fixed header
   * @param {string} [opts.fixedHeaderSelector='#layout-navbar'] - selector for header height offset
   * @param {Function} [opts.onDraw] - callback after each draw
   * @param {Function} [opts.onInitComplete] - callback after init
   * @returns {DataTable|null}
   */
  function init(opts) {
    if (!w.jQuery || !$.fn || !$.fn.DataTable) return null;
    var $t = $(opts.tableSelector);
    if (!$t.length) return null;

    // Destroy existing instance to ensure clean re-init
    if ($.fn.DataTable.isDataTable($t)) {
      $t.DataTable().clear().destroy();
    }

    var dt = $t.DataTable({
      serverSide: true,
      processing: true,
      ajax: {
        url: opts.ajaxUrl,
        type: opts.ajaxMethod || 'POST',
        data: function (d) {
          if (typeof opts.extraData === 'function') opts.extraData(d);
        },
        dataFilter: function (data) {
          try {
            var json = JSON.parse(data);
            var mapped = typeof opts.mapResponse === 'function' ? opts.mapResponse(json) : defaultMapResponse(json);
            return JSON.stringify(mapped);
          } catch (e) {
            // In case backend already returns DataTables-shaped response
            return data;
          }
        }
      },
      columns: opts.columns || [],
      order: opts.order || [[0, 'asc']],
        fixedHeader: opts.fixedHeader === false ? false : { header: true, headerOffset: getHeaderOffset(opts.fixedHeaderSelector) },
      // ??? ??????? ?? ??? ????? ?? init
      drawCallback: function () {
        if (typeof opts.onDraw === 'function') opts.onDraw(this.api());
      },
      initComplete: function () {
        if (typeof opts.onInitComplete === 'function') opts.onInitComplete(this.api());
      }
    });

    return dt;
  }

  

  /*
   * ??????? ???????? ?? ???? ???? 
   * reload to DataTable To Update Data After Any Action
   */
    function reload(selector) {
      
    if (w.jQuery && $.fn.DataTable && $.fn.DataTable.isDataTable(selector)) {
        $(selector).DataTable().ajax.reload(null, false);
        console.log(selector);
    }
  }

    // Expose globally for easy reuse across modules
  /*
   * Adding New Object On Window Object To use in any view that we need to 
   * apply on it DataTable and has 2 function 
   * 1) init that give Different Data from one module to another such as columns
   * 2) reload that reload DataTable After Action Taken Such as Add New Module 
   */
  w.ServerDataTable = { init: init, reload: reload };
})(window, window.jQuery);

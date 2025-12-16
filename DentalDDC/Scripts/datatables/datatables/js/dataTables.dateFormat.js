

jQuery.fn.dataTableExt.oSort['uk_date-pre'] = function (a) {
    a = a.slice(0, -2) + ' ' + a.slice(-2);
    var date = Date.parse(a);
    return typeof date === 'number' ? date : -1;
}
jQuery.fn.dataTableExt.oSort['uk_date-asc'] = function (a, b) {
    return ((a < b) ? -1 : ((a > b) ? 1 : 0));
}
jQuery.fn.dataTableExt.oSort['uk_date-desc'] = function (a, b) {
    return ((a < b) ? 1 : ((a > b) ? -1 : 0));
}

var table = $('#example').DataTable({
    aoColumns: [
        { sType: 'uk_date' }
    ]
});
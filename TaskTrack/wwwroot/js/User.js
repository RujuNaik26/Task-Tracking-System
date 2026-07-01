var j = jQuery.noConflict();
var dataTableUser;
function showPreloader() {
    j('.preloader1').show();
}
function hidePreloader() {
    j('.preloader1').hide();
}
// Handle toggle status event
j(document).on('change', '.user-toggle', function () {
    var userId = j(this).data('userid');
    var status = j(this).prop('checked');
    showPreloader();
    j.ajax({
        url: "/User/ToggleUserStatus",
        type: "POST",
        data: { userId: userId, status: status },
        success: function (response) {
            hidePreloader();
            if (response.success) {
                Swal.fire({
                    icon: 'success',
                    title: 'Success!',
                    text: response.message,
                    confirmButtonColor: '#3085d6'
                });
            } else {
                Swal.fire({
                    icon: 'error',
                    title: 'Oops...',
                    text: 'Failed to update user status.',
                    confirmButtonColor: '#d33'
                });
            }
        },
        error: function () {
            hidePreloader();
            Swal.fire({
                icon: 'error',
                title: 'Oops...',
                text: 'An error occurred..',
                confirmButtonColor: '#d33'
            });
        }
    });
});

j(document).ready(function () {
    dataTableUser = j('#Table_UserId').DataTable({
        "serverSide": true, // Process server side
        "deferRender": true,
        "filter": true,
        "pageLength": 10,
        "orderMulti": false, // Disable multiple column sorting
        "order": [[1, "asc"]],
        "ajax": {
            "url": "/User/GetUserLists",
            "type": "POST",
            "datatype": "json",
            "dataSrc": function (json) {
                return json.data;
            },
            "data": function (d) {
                //d.taskName = j("#clientNames").val()?.trim();
                //d.clientStatus = j("#clientstatus").val()?.trim();
                //d.clientEmail = j("#clientemail").val()?.trim();
                //d.clientCode = j("#clientcode").val()?.trim();
            },

            "complete": function () {
                hidePreloader();
                j('.container-fluid').fadeIn('slow');
                j('body').css({ 'overflow': 'visible' });
            }
        },
        "pagingType": "simple",
        "iDisplayLength": 2,
        "bFilter": false,
        "info": false, //hide pagecount info
        "searching": true,
        "processing": true,  //added loader
        "paginate": true,
        "lengthChange": false, //pagelength change
        "columns": [
            {
                "data":"UserId",
                "render": function (data, type, full, meta) {
                    return `<input type="checkbox" class="user-toggle" data-userid="${full.UserId}" ${full.isActive ? 'checked' : ''}>`;
                }
            },
            { "data": "UserName", "name": "UserName", "autoWidth": true },
            { "data": "UserEmail", "name": "UserEmail", "autoWidth": true },
            {
                "data": "CreatedDateTime", "name": "CreatedDateTime", "autoWidth": true, "render": function (data) {
                    return data === '0001-01-01T00:00:00' ? "-" : new Date(data).toLocaleDateString('en-US', { year: 'numeric', month: 'short', day: '2-digit' });
                }
            },
            {
                "data": "ModifiedDateTime", "name": "ModifiedDateTime", "autoWidth": true, "render": function (data) {
                    return data === '0001-01-01T00:00:00' ? "-" : new Date(data).toLocaleDateString('en-US', { year: 'numeric', month: 'short', day: '2-digit' });
                }
            }

        ],
        "createdRow": function (row, data, dataIndex) {
            j(row).find('td').addClass('nowraps');
        },
        "preDrawCallback": function (settings) {
            var api = this.api();
            var pageInfo = api.page.info();

            setTimeout(function () {
                if (settings._iDisplayLength > settings.fnRecordsDisplay()) {
                    j(settings.nTableWrapper).find('.dataTables_paginate').hide();
                } else {
                    j(settings.nTableWrapper).find('.dataTables_paginate').show();
                }
            }, 1000);
        },
        "initComplete": function () {
            j(".dataTables_filter input")
                .unbind()
                .bind("keyup", function (e) {
                    if (e.keyCode == 13) {
                        dataTableClient.search(j(this).val()).draw();
                    }
                    return;
                })
                .on("input", function () {
                    if (this.value == "") {
                        FirstIdclient = [0];
                        drawType = 'default';
                        dataTableClient.search("").draw();
                        FirstIdclient = [];
                    }
                });
        },
        "oLanguage": {
            "sZeroRecords": "No Records Found"
        }
    });
});
var j = jQuery.noConflict();
var dataTableTask;
function showPreloader() {
    j('.preloader1').show();
}

function hidePreloader() {
    j('.preloader1').hide();
}

j(document).ready(function () {
    dataTableTask = j('#Table_TaskId').DataTable({
        "processing": true,  // Show progress bar
        "serverSide": true, // Process server side
        "deferRender": true,
        "filter": true,
        "pageLength": 10,
        "orderMulti": false, // Disable multiple column sorting
        /*        "pageLength": 20,*/
        "order": [[1, "asc"]],
        "ajax": {
            "url": "/Task/GetTaskLists",
            "type": "POST",
            "datatype": "json",
            "dataSrc": function (json) {
                json.data.forEach(function (item) {
                    item.Id = item.Id;
                });
                return json.data;
            },
            "data": function (d) {
                //d.drawType = drawTypeclient; // Assign the current drawType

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
        "searching": false,
        "processing": true,  //added loader
        "paginate": true,
        "lengthChange": false, //pagelength change
        "columns": [
            {
                "render": function (data, type, full, meta) {
                    return '<a href="/Task/EditTask?Id=' + full.TaskId + '" id="editLink"><i class="bi bi-pencil" style="color:orange;"></i></a> | ' +
                        '<a href="javascript:void(0);" id="deleteLink" onclick="DeleteTask(' + full.TaskId + ')"><i class="bi bi-trash-fill" style="color:red"></i></a> ';
                }
            },
            { "data": "TaskTitle", "name": "TaskTitle", "autoWidth": true },
            { "data": "Description", "name": "Description", "autoWidth": true },
            {
                "data": "Priority",
                "name": "Priority",
                "autoWidth": true,
                "render": function (data, type, row) {
                    if (type === 'display') {
                        switch (data) {
                            case 'Low':
                                return '<span class="badge bg-success">Low</span>';
                            case 'Medium':
                                return '<span class="badge bg-warning text-dark">Medium</span>';
                            case 'High':
                                return '<span class="badge bg-danger">High</span>';
                            default:
                                return data;
                        }
                    }
                    return data;  // for sorting, searching etc.
                }
            },
            { "data": "DueDate", "name": "DueDate", "autoWidth": true },
            {
                "data": "Status", "name": "Status", "autoWidth": true,
                "render": function (data, type, row) {
                    let badgeClass = ""; 
                    switch (data) {
                        case "Pending":
                            badgeClass = "bg-warning text-dark";
                            break;
                        case "In Progress":
                            badgeClass = "bg-info text-dark";
                            break;
                        case "Completed":
                            badgeClass = "bg-success";
                            break;
                        default:
                            badgeClass = "bg-secondary";
                            break;
                    }
                    return '<span class="badge ' + badgeClass + '">' + data + '</span>';
                }
            },
            {
                "data": "AttachmentPath",
                "render": function (data) {
                    if (data) {
                        var ext = data.split('.').pop().toLowerCase();
                        if (ext === "pdf") {
                            return '<a href="' + data + '" target="_blank"><i class="bi bi-file-earmark-pdf-fill" style="color:red;"></i> View PDF</a>';
                        } else if (ext === "jpg" || ext === "jpeg" || ext === "png") {
                            return '<img src="' + data + '" width="50" height="50" />';
                        } else {
                            return '<a href="' + data + '" target="_blank">Download</a>';
                        }
                    }
                    return 'No Attachment';
                }
            }
        ],
        "createdRow": function (row, data, dataIndex) {
            j(row).find('td').addClass('nowraps');
        },
        "preDrawCallback": function (settings) {
            var api = this.api();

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

function DeleteTask(taskId) {
    Swal.fire({
        title: 'Are you sure?',
        text: "You want to delete this task?",
        icon: 'warning',
        showCancelButton: true,
        confirmButtonColor: '#d33',
        cancelButtonColor: '#6c757d',
        confirmButtonText: 'Yes, delete it!'
    }).then((result) => {
        if (result.isConfirmed) {
            $.ajax({
                url: "/Task/DeleteTask",
                type: "POST",
                data: { id: taskId },
                success: function (response) {
                    if (response.success) {
                        Swal.fire({
                            icon: 'success',
                            title: 'Deleted!',
                            text: response.message,
                            timer: 2000,
                            showConfirmButton: false
                        }).then(() => {
                            $('#taskTable').DataTable().ajax.reload(); // assuming your table ID is taskTable
                        });
                    } else {
                        Swal.fire('Error!', 'Failed to delete the task.', 'error');
                    }
                },
                error: function () {
                    Swal.fire('Oops!', 'Something went wrong.', 'error');
                }
            });
        }
    });
}

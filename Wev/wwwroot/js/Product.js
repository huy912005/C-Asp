let table;

$(document).ready(function () {
    validate();
});

function validate() {
    table = $('#productTable').DataTable({
        "ajax": {
            "url": "/admin/product/getall",
            "dataSrc": "data"
        },
        "columns": [
            { "data": "title", "width": "10%", "className": "text-center" },
            { "data": "author", "width": "10%", "className": "text-center" },
            { "data": "isbn", "width": "10%", "className": "text-center" },
            { "data": "price50", "width": "10%", "className": "text-center" },
            { "data": "category.name", "width": "10%", "className": "text-center" },
            {
                "data": "id",
                "render": function (data) {
                    return `
                        <div>
                            <a href="/Admin/Product/UpSert?id=${data}" style="color:blue">
                                <i class="bi bi-pencil-square"></i>
                            </a>
                            <a onclick="deleteItem('/Admin/Product/Delete?id=${data}')" style="color:green">
                                <i class="bi bi-trash3"></i>
                            </a>
                        </div>
                    `;
                },
                "width": "10%",
                "className": "text-center"
            }
        ]
    });
}
function deleteItem (url){
    Swal.fire({
        title: "Are you sure?",
        text: "You won't be able to revert this!",
        icon: "warning",
        showCancelButton: true,
        confirmButtonColor: "#3085d6",
        cancelButtonColor: "#d33",
        confirmButtonText: "Yes, delete it!"
    }).then((result) => {
        if (result.isConfirmed) {
            $.ajax({
                url: url,
                type: "DELETE",
                success: function( data) {
                    debugger;
                    if (data.success == true) {
                        toastr.success(data.message);
                        table.ajax.reload(null, false);
                    }
                    else
                        toastr.error(data.message);
                }
            })
        }
    });
}

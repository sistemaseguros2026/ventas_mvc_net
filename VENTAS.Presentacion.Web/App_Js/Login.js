$(document).ready(function () {
    $("#frmLogin").validate({
        rules: {
            txtUsuario: { required: true },
            txtContrasenia: { required: true }
        }
    });


    $("#btnLogin").click(function (e) {
        e.preventDefault();
        $(".error").hide();
        if ($("#frmLogin").valid()) {

            var usuario = { USUARIO: $("#txtUsuario").val(), CONTRASENIA: $("#txtContrasenia").val() };
            AjaxRequest({
                url: "/App/Autenticar",
                data: { usuario: usuario },
                success: function (response) {
                    if (response.StateResult == undefined) {
                        console.log("Puma",response)
                        AjaxRedirectPost("/App/Index");
                    } else {
                        console.log("Puma1", response)
                        if (response.StateResult) {
                            console.log("Puma2", response)
                            AjaxRedirectPost("/App/Index");
                        } else {
                            console.log("Puma3", response)
                            $("#login-error").text(response.Message);
                            $("#login-error").show();
                        }
                    }
                 
                }
            });
        }


    });

});
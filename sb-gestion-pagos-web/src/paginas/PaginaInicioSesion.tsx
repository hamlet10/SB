import { useState } from 'react';
import { Navigate, useNavigate } from 'react-router-dom';
import { CampoTexto, Mensaje, describirError } from '../componentes/Comunes';
import { usarAutenticacion } from '../contextos/ContextoAutenticacion';

const RUTA_LOGO = '/recursos/SUPERINTENDENCIA_DE_BANCOS.png';
const RUTA_INICIO = '/inicio';

export function PaginaInicioSesion() {
  const { estaAutenticado, iniciarSesion } = usarAutenticacion();
  const navegar = useNavigate();

  const [nombreUsuario, establecerNombreUsuario] = useState('');
  const [contrasena, establecerContrasena] = useState('');
  const [error, establecerError] = useState<{ texto: string; detalles: string[] } | null>(null);
  const [procesando, establecerProcesando] = useState(false);

  if (estaAutenticado) {
    return <Navigate to={RUTA_INICIO} replace />;
  }

  async function manejarEnvio(evento: React.FormEvent) {
    evento.preventDefault();
    establecerError(null);

    if (!nombreUsuario.trim() || !contrasena) {
      establecerError({ texto: 'Escriba su usuario y su contrasena.', detalles: [] });
      return;
    }

    establecerProcesando(true);

    try {
      await iniciarSesion(nombreUsuario.trim(), contrasena);
      navegar(RUTA_INICIO, { replace: true });
    } catch (errorCapturado) {
      establecerError(describirError(errorCapturado));
    } finally {
      establecerProcesando(false);
    }
  }

  return (
    <div className="pantalla-inicio-sesion">
      <div className="panel-inicio-sesion">
        <div className="panel-inicio-sesion__logo">
          <img src={RUTA_LOGO} alt="Superintendencia de Bancos de la Republica Dominicana" />
        </div>

        <h1 className="panel-inicio-sesion__titulo">Gestion de Pagos de Empleados</h1>
        <p className="panel-inicio-sesion__subtitulo">
          Ingrese sus credenciales para acceder al sistema.
        </p>

        {error && <Mensaje tipo="error" texto={error.texto} detalles={error.detalles} />}

        <form onSubmit={manejarEnvio} noValidate>
          <CampoTexto
            etiqueta="Usuario"
            valor={nombreUsuario}
            alCambiar={establecerNombreUsuario}
            requerido
          />
          <CampoTexto
            etiqueta="Contrasena"
            tipo="password"
            valor={contrasena}
            alCambiar={establecerContrasena}
            requerido
          />
          <button type="submit" className="boton boton--primario" disabled={procesando}>
            {procesando ? 'Validando...' : 'Iniciar sesion'}
          </button>
        </form>

        <div className="credenciales-demostracion">
          Credenciales de demostracion:
          <br />
          Administrador: <code>administrador</code> / <code>Admin*2025</code>
          <br />
          Consulta: <code>usuario</code> / <code>Usuario*2025</code>
        </div>
      </div>
    </div>
  );
}

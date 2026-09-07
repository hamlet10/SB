import { useCallback, useEffect, useState } from 'react';
import {
  Cargando,
  CampoSeleccion,
  CampoTexto,
  EtiquetaEstado,
  Mensaje,
  Tarjeta,
  VentanaModal,
  describirError,
  formatearFecha,
} from '../componentes/Comunes';
import { servicioUsuarios } from '../api/servicios';
import { usarAutenticacion } from '../contextos/ContextoAutenticacion';
import type { RolUsuario, SolicitudUsuario, Usuario } from '../tipos/modelos';

const LONGITUD_MINIMA_USUARIO = 4;
const LONGITUD_MINIMA_NOMBRE = 3;
const LONGITUD_MINIMA_CONTRASENA = 8;
const PATRON_CORREO = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

const OPCIONES_ROL = [
  { valor: 'Administrador', texto: 'Administrador' },
  { valor: 'Usuario', texto: 'Usuario' },
];

const OPCIONES_ACTIVO = [
  { valor: 'true', texto: 'Activo' },
  { valor: 'false', texto: 'Inactivo' },
];

const SOLICITUD_VACIA: SolicitudUsuario = {
  nombreUsuario: '',
  nombreCompleto: '',
  correoElectronico: '',
  contrasena: '',
  rol: 'Usuario',
  estaActivo: true,
};

/** Gestion de usuarios y roles (RF-05). Solo accesible para el rol Administrador. */
export function PaginaUsuarios() {
  const { usuario: usuarioAutenticado } = usarAutenticacion();

  const [usuarios, establecerUsuarios] = useState<Usuario[]>([]);
  const [cargando, establecerCargando] = useState(true);
  const [guardando, establecerGuardando] = useState(false);
  const [error, establecerError] = useState<{ texto: string; detalles: string[] } | null>(null);
  const [aviso, establecerAviso] = useState<string | null>(null);

  const [formularioAbierto, establecerFormularioAbierto] = useState(false);
  const [usuarioEnFormulario, establecerUsuarioEnFormulario] = useState<Usuario | null>(null);
  const [datosFormulario, establecerDatosFormulario] = useState<SolicitudUsuario>(SOLICITUD_VACIA);
  const [erroresFormulario, establecerErroresFormulario] = useState<Record<string, string>>({});
  const [usuarioPorEliminar, establecerUsuarioPorEliminar] = useState<Usuario | null>(null);

  const consultar = useCallback(async () => {
    establecerCargando(true);
    establecerError(null);

    try {
      establecerUsuarios(await servicioUsuarios.listar());
    } catch (errorCapturado) {
      establecerError(describirError(errorCapturado));
    } finally {
      establecerCargando(false);
    }
  }, []);

  useEffect(() => {
    void consultar();
  }, [consultar]);

  function abrirFormulario(usuario: Usuario | null) {
    establecerUsuarioEnFormulario(usuario);
    establecerDatosFormulario(
      usuario
        ? {
            nombreUsuario: usuario.nombreUsuario,
            nombreCompleto: usuario.nombreCompleto,
            correoElectronico: usuario.correoElectronico,
            contrasena: '',
            rol: usuario.rol,
            estaActivo: usuario.estaActivo,
          }
        : SOLICITUD_VACIA,
    );
    establecerErroresFormulario({});
    establecerFormularioAbierto(true);
  }

  function validarFormulario(): Record<string, string> {
    const errores: Record<string, string> = {};

    if (datosFormulario.nombreUsuario.trim().length < LONGITUD_MINIMA_USUARIO) {
      errores.nombreUsuario = 'El nombre de usuario debe tener al menos 4 caracteres.';
    }

    if (datosFormulario.nombreCompleto.trim().length < LONGITUD_MINIMA_NOMBRE) {
      errores.nombreCompleto = 'Escriba el nombre completo del usuario.';
    }

    if (!PATRON_CORREO.test(datosFormulario.correoElectronico.trim())) {
      errores.correoElectronico = 'Escriba un correo electronico valido.';
    }

    const contrasena = datosFormulario.contrasena ?? '';
    const contrasenaRequerida = usuarioEnFormulario === null;

    if ((contrasenaRequerida || contrasena.length > 0) && contrasena.length < LONGITUD_MINIMA_CONTRASENA) {
      errores.contrasena = 'La contrasena debe tener al menos 8 caracteres.';
    }

    return errores;
  }

  async function guardarUsuario(evento: React.FormEvent) {
    evento.preventDefault();

    const errores = validarFormulario();
    establecerErroresFormulario(errores);

    if (Object.keys(errores).length > 0) {
      return;
    }

    establecerGuardando(true);
    establecerError(null);

    const solicitud: SolicitudUsuario = {
      ...datosFormulario,
      nombreUsuario: datosFormulario.nombreUsuario.trim(),
      nombreCompleto: datosFormulario.nombreCompleto.trim(),
      correoElectronico: datosFormulario.correoElectronico.trim(),
      contrasena: datosFormulario.contrasena ? datosFormulario.contrasena : undefined,
    };

    try {
      if (usuarioEnFormulario) {
        await servicioUsuarios.actualizar(usuarioEnFormulario.id, solicitud);
        establecerAviso('El usuario fue actualizado.');
      } else {
        await servicioUsuarios.crear(solicitud);
        establecerAviso('El usuario fue creado.');
      }

      establecerFormularioAbierto(false);
      await consultar();
    } catch (errorCapturado) {
      establecerError(describirError(errorCapturado));
    } finally {
      establecerGuardando(false);
    }
  }

  async function confirmarEliminacion() {
    if (!usuarioPorEliminar) {
      return;
    }

    establecerGuardando(true);
    establecerError(null);

    try {
      await servicioUsuarios.eliminar(usuarioPorEliminar.id);
      establecerAviso(`Se elimino el usuario ${usuarioPorEliminar.nombreUsuario}.`);
      establecerUsuarioPorEliminar(null);
      await consultar();
    } catch (errorCapturado) {
      establecerError(describirError(errorCapturado));
      establecerUsuarioPorEliminar(null);
    } finally {
      establecerGuardando(false);
    }
  }

  return (
    <>
      {error && <Mensaje tipo="error" texto={error.texto} detalles={error.detalles} />}
      {aviso && <Mensaje tipo="exito" texto={aviso} />}

      <Tarjeta
        titulo="Usuarios del sistema"
        descripcion="El rol Administrador gestiona registros; el rol Usuario consulta y genera reportes."
        acciones={
          <button type="button" className="boton boton--primario" onClick={() => abrirFormulario(null)}>
            Crear usuario
          </button>
        }
      >
        {cargando ? (
          <Cargando />
        ) : (
          <div className="contenedor-tabla">
            <table className="tabla">
              <thead>
                <tr>
                  <th>Usuario</th>
                  <th>Nombre completo</th>
                  <th>Correo electronico</th>
                  <th>Rol</th>
                  <th>Estado</th>
                  <th>Ultimo acceso</th>
                  <th aria-label="Acciones" />
                </tr>
              </thead>
              <tbody>
                {usuarios.map((usuario) => (
                  <tr key={usuario.id}>
                    <td>{usuario.nombreUsuario}</td>
                    <td>{usuario.nombreCompleto}</td>
                    <td>{usuario.correoElectronico}</td>
                    <td>
                      <span className="etiqueta-tipo">{usuario.rol}</span>
                    </td>
                    <td>
                      <EtiquetaEstado estado={usuario.estaActivo ? 'Activo' : 'Inactivo'} />
                    </td>
                    <td>{formatearFecha(usuario.fechaUltimoAcceso)}</td>
                    <td>
                      <div className="tabla__acciones">
                        <button
                          type="button"
                          className="boton boton--secundario"
                          onClick={() => abrirFormulario(usuario)}
                        >
                          Editar
                        </button>
                        <button
                          type="button"
                          className="boton boton--peligro"
                          disabled={usuario.id === usuarioAutenticado?.id}
                          title={
                            usuario.id === usuarioAutenticado?.id
                              ? 'No puede eliminar su propio usuario.'
                              : undefined
                          }
                          onClick={() => establecerUsuarioPorEliminar(usuario)}
                        >
                          Eliminar
                        </button>
                      </div>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </Tarjeta>

      {formularioAbierto && (
        <VentanaModal
          titulo={usuarioEnFormulario ? 'Editar usuario' : 'Crear usuario'}
          descripcion={
            usuarioEnFormulario
              ? 'Deje la contrasena vacia para conservar la actual.'
              : 'La contrasena se almacena cifrada, nunca en texto plano.'
          }
          alCerrar={() => establecerFormularioAbierto(false)}
        >
          <form onSubmit={guardarUsuario} noValidate>
            <div className="rejilla-campos">
              <CampoTexto
                etiqueta="Nombre de usuario"
                valor={datosFormulario.nombreUsuario}
                alCambiar={(valor) =>
                  establecerDatosFormulario((anterior) => ({ ...anterior, nombreUsuario: valor }))
                }
                requerido
                error={erroresFormulario.nombreUsuario}
              />
              <CampoTexto
                etiqueta="Nombre completo"
                valor={datosFormulario.nombreCompleto}
                alCambiar={(valor) =>
                  establecerDatosFormulario((anterior) => ({ ...anterior, nombreCompleto: valor }))
                }
                requerido
                error={erroresFormulario.nombreCompleto}
              />
              <CampoTexto
                etiqueta="Correo electronico"
                tipo="email"
                valor={datosFormulario.correoElectronico}
                alCambiar={(valor) =>
                  establecerDatosFormulario((anterior) => ({
                    ...anterior,
                    correoElectronico: valor,
                  }))
                }
                requerido
                error={erroresFormulario.correoElectronico}
              />
              <CampoTexto
                etiqueta="Contrasena"
                tipo="password"
                valor={datosFormulario.contrasena ?? ''}
                alCambiar={(valor) =>
                  establecerDatosFormulario((anterior) => ({ ...anterior, contrasena: valor }))
                }
                requerido={usuarioEnFormulario === null}
                ayuda="Minimo 8 caracteres."
                error={erroresFormulario.contrasena}
              />
              <CampoSeleccion
                etiqueta="Rol"
                valor={datosFormulario.rol}
                alCambiar={(valor) =>
                  establecerDatosFormulario((anterior) => ({
                    ...anterior,
                    rol: valor as RolUsuario,
                  }))
                }
                opciones={OPCIONES_ROL}
                requerido
              />
              <CampoSeleccion
                etiqueta="Estado"
                valor={String(datosFormulario.estaActivo)}
                alCambiar={(valor) =>
                  establecerDatosFormulario((anterior) => ({
                    ...anterior,
                    estaActivo: valor === 'true',
                  }))
                }
                opciones={OPCIONES_ACTIVO}
                requerido
              />
            </div>

            <div className="grupo-botones grupo-botones--derecha" style={{ marginTop: '22px' }}>
              <button
                type="button"
                className="boton boton--secundario"
                onClick={() => establecerFormularioAbierto(false)}
              >
                Cancelar
              </button>
              <button type="submit" className="boton boton--primario" disabled={guardando}>
                {guardando ? 'Guardando...' : 'Guardar'}
              </button>
            </div>
          </form>
        </VentanaModal>
      )}

      {usuarioPorEliminar && (
        <VentanaModal
          titulo="Confirmar eliminacion"
          descripcion={`Se eliminara el usuario ${usuarioPorEliminar.nombreUsuario}.`}
          alCerrar={() => establecerUsuarioPorEliminar(null)}
        >
          <div className="grupo-botones grupo-botones--derecha">
            <button
              type="button"
              className="boton boton--secundario"
              onClick={() => establecerUsuarioPorEliminar(null)}
            >
              Cancelar
            </button>
            <button
              type="button"
              className="boton boton--acento"
              disabled={guardando}
              onClick={confirmarEliminacion}
            >
              Eliminar usuario
            </button>
          </div>
        </VentanaModal>
      )}
    </>
  );
}

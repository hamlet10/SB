import { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import {
  Cargando,
  Mensaje,
  Tarjeta,
  describirError,
  formatearMoneda,
} from '../componentes/Comunes';
import { FormularioEmpleado } from '../componentes/FormularioEmpleado';
import { servicioEmpleados, servicioTiposEmpleado } from '../api/servicios';
import type { DefinicionTipoEmpleado, Empleado, SolicitudEmpleado } from '../tipos/modelos';

const RUTA_CONSULTA = '/consulta';

/**
 * Pantalla "Crear registro" de la maqueta. El formulario se arma con los campos que
 * declara cada tipo de empleado en la API, y al guardar muestra el pago calculado
 * con su desglose.
 */
export function PaginaCrearRegistro() {
  const navegar = useNavigate();

  const [tipos, establecerTipos] = useState<DefinicionTipoEmpleado[]>([]);
  const [departamentos, establecerDepartamentos] = useState<string[]>([]);
  const [cargando, establecerCargando] = useState(true);
  const [guardando, establecerGuardando] = useState(false);
  const [error, establecerError] = useState<{ texto: string; detalles: string[] } | null>(null);
  const [empleadoCreado, establecerEmpleadoCreado] = useState<Empleado | null>(null);
  const [claveFormulario, establecerClaveFormulario] = useState(0);

  useEffect(() => {
    let vigente = true;

    async function cargar() {
      try {
        const [tiposObtenidos, departamentosObtenidos] = await Promise.all([
          servicioTiposEmpleado.listar(),
          servicioEmpleados.listarDepartamentos(),
        ]);

        if (!vigente) {
          return;
        }

        establecerTipos(tiposObtenidos);
        establecerDepartamentos(departamentosObtenidos);
      } catch (errorCapturado) {
        if (vigente) {
          establecerError(describirError(errorCapturado));
        }
      } finally {
        if (vigente) {
          establecerCargando(false);
        }
      }
    }

    void cargar();
    return () => {
      vigente = false;
    };
  }, []);

  async function crearEmpleado(solicitud: SolicitudEmpleado) {
    establecerGuardando(true);
    establecerError(null);
    establecerEmpleadoCreado(null);

    try {
      const empleado = await servicioEmpleados.crear(solicitud);
      establecerEmpleadoCreado(empleado);
      establecerClaveFormulario((anterior) => anterior + 1);

      if (!departamentos.includes(empleado.departamento)) {
        establecerDepartamentos((anterior) => [...anterior, empleado.departamento].sort());
      }
    } catch (errorCapturado) {
      establecerError(describirError(errorCapturado));
    } finally {
      establecerGuardando(false);
    }
  }

  if (cargando) {
    return <Cargando />;
  }

  return (
    <>
      {error && <Mensaje tipo="error" texto={error.texto} detalles={error.detalles} />}

      {empleadoCreado && (
        <Tarjeta
          titulo="Registro creado correctamente"
          descripcion={`${empleadoCreado.nombreCompleto} fue registrado como ${empleadoCreado.nombreTipo}.`}
          acciones={
            <button
              type="button"
              className="boton boton--secundario"
              onClick={() => navegar(RUTA_CONSULTA)}
            >
              Ir a la consulta
            </button>
          }
        >
          <div className="rejilla-indicadores">
            <article className="indicador">
              <div className="indicador__etiqueta">Pago semanal calculado</div>
              <div className="indicador__valor">{formatearMoneda(empleadoCreado.pagoSemanal)}</div>
              <div className="indicador__detalle">Segun la formula de su tipo de contrato</div>
            </article>
          </div>

          <ul className="desglose" style={{ marginTop: '16px' }}>
            {empleadoCreado.conceptosPago.map((concepto) => (
              <li key={concepto.descripcion}>
                <span className="desglose__concepto">
                  {concepto.descripcion}: {concepto.formula}
                </span>
                <span className="desglose__monto">{formatearMoneda(concepto.monto)}</span>
              </li>
            ))}
          </ul>
        </Tarjeta>
      )}

      <Tarjeta
        titulo="Datos del empleado"
        descripcion="Los campos varian segun el tipo de contrato seleccionado. Los marcados con asterisco son obligatorios."
      >
        <FormularioEmpleado
          key={claveFormulario}
          tipos={tipos}
          departamentosSugeridos={departamentos}
          textoBotonGuardar="Registrar empleado"
          guardando={guardando}
          alGuardar={crearEmpleado}
        />
      </Tarjeta>
    </>
  );
}

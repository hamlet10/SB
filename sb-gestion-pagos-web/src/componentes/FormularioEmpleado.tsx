import { useEffect, useMemo, useState } from 'react';
import { CampoNumero, CampoSeleccion, CampoTexto } from './Comunes';
import type {
  CampoTipoEmpleado,
  DefinicionTipoEmpleado,
  Empleado,
  EstadoEmpleado,
  SolicitudEmpleado,
} from '../tipos/modelos';

const FACTOR_PORCENTAJE = 100;
const LONGITUD_MINIMA_TEXTO = 2;
const LONGITUD_MINIMA_SEGURO_SOCIAL = 5;

const OPCIONES_ESTADO = [
  { valor: 'Activo', texto: 'Activo' },
  { valor: 'Inactivo', texto: 'Inactivo' },
];

interface DatosComunes {
  primerNombre: string;
  apellidoPaterno: string;
  numeroSeguroSocial: string;
  departamento: string;
  estado: EstadoEmpleado;
}

const DATOS_COMUNES_VACIOS: DatosComunes = {
  primerNombre: '',
  apellidoPaterno: '',
  numeroSeguroSocial: '',
  departamento: '',
  estado: 'Activo',
};

/**
 * Convierte el valor que se muestra en pantalla al valor que espera la API.
 * Las tarifas se capturan como porcentaje (mas natural para el usuario) y se
 * envian como proporcion entre 0 y 1.
 */
function convertirAValorApi(campo: CampoTipoEmpleado, valorEnPantalla: number): number {
  return campo.clase === 'Porcentaje' ? valorEnPantalla / FACTOR_PORCENTAJE : valorEnPantalla;
}

function convertirAValorPantalla(campo: CampoTipoEmpleado, valorApi: number): number {
  return campo.clase === 'Porcentaje' ? valorApi * FACTOR_PORCENTAJE : valorApi;
}

function obtenerLimiteEnPantalla(campo: CampoTipoEmpleado, limite: number | null): number | null {
  if (limite === null) {
    return null;
  }
  return campo.clase === 'Porcentaje' ? limite * FACTOR_PORCENTAJE : limite;
}

function describirUnidad(campo: CampoTipoEmpleado): string {
  if (campo.clase === 'Moneda') {
    return 'Monto en pesos dominicanos.';
  }
  if (campo.clase === 'Porcentaje') {
    return 'Se captura como porcentaje, por ejemplo 5.5 para 5.5 %.';
  }
  return '';
}

/**
 * Formulario de captura de empleados. Los campos especificos se construyen a partir
 * de los metadatos que publica la API, de modo que un tipo de empleado nuevo aparece
 * en pantalla sin modificar este componente (RNF-02).
 */
export function FormularioEmpleado({
  tipos,
  departamentosSugeridos,
  empleadoExistente,
  textoBotonGuardar,
  guardando,
  alGuardar,
  alCancelar,
}: {
  tipos: DefinicionTipoEmpleado[];
  departamentosSugeridos: string[];
  empleadoExistente?: Empleado;
  textoBotonGuardar: string;
  guardando: boolean;
  alGuardar: (solicitud: SolicitudEmpleado) => void;
  alCancelar?: () => void;
}) {
  const [claveTipo, establecerClaveTipo] = useState<string>(
    empleadoExistente?.claveTipo ?? tipos[0]?.claveTipo ?? '',
  );
  const [datosComunes, establecerDatosComunes] = useState<DatosComunes>(
    empleadoExistente
      ? {
          primerNombre: empleadoExistente.primerNombre,
          apellidoPaterno: empleadoExistente.apellidoPaterno,
          numeroSeguroSocial: empleadoExistente.numeroSeguroSocial,
          departamento: empleadoExistente.departamento,
          estado: empleadoExistente.estado,
        }
      : DATOS_COMUNES_VACIOS,
  );
  const [valoresEspecificos, establecerValoresEspecificos] = useState<Record<string, string>>({});
  const [errores, establecerErrores] = useState<Record<string, string>>({});

  const tipoSeleccionado = useMemo(
    () => tipos.find((tipo) => tipo.claveTipo === claveTipo),
    [tipos, claveTipo],
  );

  // Al cambiar de tipo se reconstruyen los campos especificos, precargando los
  // valores del empleado en edicion cuando corresponden al mismo tipo.
  useEffect(() => {
    if (!tipoSeleccionado) {
      return;
    }

    const valoresIniciales: Record<string, string> = {};

    tipoSeleccionado.campos.forEach((campo) => {
      const valorGuardado = empleadoExistente?.valoresEspecificos?.[campo.clave];
      valoresIniciales[campo.clave] =
        empleadoExistente && empleadoExistente.claveTipo === tipoSeleccionado.claveTipo && valorGuardado !== undefined
          ? String(convertirAValorPantalla(campo, valorGuardado))
          : '';
    });

    establecerValoresEspecificos(valoresIniciales);
  }, [tipoSeleccionado, empleadoExistente]);

  function actualizarComun(clave: keyof DatosComunes, valor: string) {
    establecerDatosComunes((anterior) => ({ ...anterior, [clave]: valor }));
  }

  function validar(): Record<string, string> {
    const nuevosErrores: Record<string, string> = {};

    if (datosComunes.primerNombre.trim().length < LONGITUD_MINIMA_TEXTO) {
      nuevosErrores.primerNombre = 'Escriba el primer nombre (minimo 2 caracteres).';
    }

    if (datosComunes.apellidoPaterno.trim().length < LONGITUD_MINIMA_TEXTO) {
      nuevosErrores.apellidoPaterno = 'Escriba el apellido paterno (minimo 2 caracteres).';
    }

    if (datosComunes.numeroSeguroSocial.trim().length < LONGITUD_MINIMA_SEGURO_SOCIAL) {
      nuevosErrores.numeroSeguroSocial = 'Escriba el numero de seguro social (minimo 5 caracteres).';
    }

    if (datosComunes.departamento.trim().length < LONGITUD_MINIMA_TEXTO) {
      nuevosErrores.departamento = 'Indique el departamento al que pertenece.';
    }

    if (!tipoSeleccionado) {
      nuevosErrores.claveTipo = 'Seleccione el tipo de empleado.';
      return nuevosErrores;
    }

    tipoSeleccionado.campos.forEach((campo) => {
      const textoValor = valoresEspecificos[campo.clave] ?? '';

      if (textoValor.trim() === '') {
        nuevosErrores[campo.clave] = `Indique ${campo.etiqueta.toLowerCase()}.`;
        return;
      }

      const valorNumerico = Number(textoValor);

      if (Number.isNaN(valorNumerico)) {
        nuevosErrores[campo.clave] = 'Escriba un valor numerico valido.';
        return;
      }

      const minimo = obtenerLimiteEnPantalla(campo, campo.valorMinimo) ?? 0;
      const maximo = obtenerLimiteEnPantalla(campo, campo.valorMaximo);

      if (valorNumerico < minimo) {
        nuevosErrores[campo.clave] = `El valor no puede ser menor que ${minimo}.`;
        return;
      }

      if (maximo !== null && valorNumerico > maximo) {
        nuevosErrores[campo.clave] = `El valor no puede ser mayor que ${maximo}.`;
      }
    });

    return nuevosErrores;
  }

  function manejarEnvio(evento: React.FormEvent) {
    evento.preventDefault();

    const nuevosErrores = validar();
    establecerErrores(nuevosErrores);

    if (Object.keys(nuevosErrores).length > 0 || !tipoSeleccionado) {
      return;
    }

    const valoresParaApi: Record<string, number> = {};

    tipoSeleccionado.campos.forEach((campo) => {
      valoresParaApi[campo.clave] = convertirAValorApi(
        campo,
        Number(valoresEspecificos[campo.clave]),
      );
    });

    alGuardar({
      claveTipo: tipoSeleccionado.claveTipo,
      primerNombre: datosComunes.primerNombre.trim(),
      apellidoPaterno: datosComunes.apellidoPaterno.trim(),
      numeroSeguroSocial: datosComunes.numeroSeguroSocial.trim(),
      departamento: datosComunes.departamento.trim(),
      estado: datosComunes.estado,
      valoresEspecificos: valoresParaApi,
    });
  }

  return (
    <form onSubmit={manejarEnvio} noValidate>
      <datalist id="lista-departamentos">
        {departamentosSugeridos.map((departamento) => (
          <option key={departamento} value={departamento} />
        ))}
      </datalist>

      <div className="rejilla-campos">
        <CampoSeleccion
          etiqueta="Tipo de empleado"
          valor={claveTipo}
          alCambiar={establecerClaveTipo}
          opciones={tipos.map((tipo) => ({ valor: tipo.claveTipo, texto: tipo.nombre }))}
          requerido
          deshabilitado={empleadoExistente !== undefined}
          ayuda={
            empleadoExistente
              ? 'El tipo no se modifica en un registro existente.'
              : tipoSeleccionado?.descripcionFormula
          }
          error={errores.claveTipo}
        />

        <CampoTexto
          etiqueta="Primer nombre"
          valor={datosComunes.primerNombre}
          alCambiar={(valor) => actualizarComun('primerNombre', valor)}
          requerido
          error={errores.primerNombre}
        />

        <CampoTexto
          etiqueta="Apellido paterno"
          valor={datosComunes.apellidoPaterno}
          alCambiar={(valor) => actualizarComun('apellidoPaterno', valor)}
          requerido
          error={errores.apellidoPaterno}
        />

        <CampoTexto
          etiqueta="Numero de seguro social"
          valor={datosComunes.numeroSeguroSocial}
          alCambiar={(valor) => actualizarComun('numeroSeguroSocial', valor)}
          requerido
          marcador="001-0000000"
          error={errores.numeroSeguroSocial}
        />

        <label className="campo">
          <span className="campo__etiqueta">
            Departamento<span className="campo__requerido">*</span>
          </span>
          <input
            className={`campo__control${errores.departamento ? ' campo__control--invalido' : ''}`}
            list="lista-departamentos"
            value={datosComunes.departamento}
            onChange={(evento) => actualizarComun('departamento', evento.target.value)}
          />
          {errores.departamento ? (
            <span className="campo__error">{errores.departamento}</span>
          ) : (
            <span className="campo__ayuda">Escriba uno nuevo o elija uno existente.</span>
          )}
        </label>

        <CampoSeleccion
          etiqueta="Estado"
          valor={datosComunes.estado}
          alCambiar={(valor) => actualizarComun('estado', valor)}
          opciones={OPCIONES_ESTADO}
          requerido
        />

        {tipoSeleccionado?.campos.map((campo) => (
          <CampoNumero
            key={campo.clave}
            etiqueta={campo.clase === 'Porcentaje' ? `${campo.etiqueta} (%)` : campo.etiqueta}
            valor={valoresEspecificos[campo.clave] ?? ''}
            alCambiar={(valor) =>
              establecerValoresEspecificos((anterior) => ({ ...anterior, [campo.clave]: valor }))
            }
            requerido
            minimo={obtenerLimiteEnPantalla(campo, campo.valorMinimo) ?? 0}
            maximo={obtenerLimiteEnPantalla(campo, campo.valorMaximo)}
            ayuda={`${campo.ayuda} ${describirUnidad(campo)}`.trim()}
            error={errores[campo.clave]}
          />
        ))}
      </div>

      <div className="grupo-botones grupo-botones--derecha" style={{ marginTop: '22px' }}>
        {alCancelar && (
          <button type="button" className="boton boton--secundario" onClick={alCancelar}>
            Cancelar
          </button>
        )}
        <button type="submit" className="boton boton--primario" disabled={guardando}>
          {guardando ? 'Guardando...' : textoBotonGuardar}
        </button>
      </div>
    </form>
  );
}

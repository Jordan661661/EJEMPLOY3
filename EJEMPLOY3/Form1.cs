using System;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Drawing;

namespace EJEMPLOY3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            EnsurePaymentsFileInitialized();
        }

        // Archivo paths
        const string SECUENCIAL_TXT = "reporte_mensual.txt";
        const string INDEXED_DATA = "estudiantes.dat";
        const string INDEX_FILE = "indice.idx";
        const string PAYMENTS_FILE = "pagos.dat";
        const int HASH_SLOTS = 100;

        const int NAME_BYTES = 100;
        const int CAREER_BYTES = 100;
        const int STUDENT_RECORD_SIZE = 4 + NAME_BYTES + CAREER_BYTES + 4 + 1;
        const int INDEX_RECORD_SIZE = 4 + 4;
        const int PAYMENT_SLOT_SIZE = 4 + 8 + 1;

        // ------------------ Secuencial (.txt) ------------------
        private void btnSecAdd_Click(object sender, EventArgs e)
        {
            try
            {
                var mat = txtSecMat.Text.Trim();
                var nombre = txtSecNombre.Text.Trim();
                var carrera = txtSecCarrera.Text.Trim();
                var nota = txtSecCalif.Text.Trim();
                var line = $"{mat},{EscapeCsv(nombre)},{EscapeCsv(carrera)},{nota}";
                File.AppendAllText(SECUENCIAL_TXT, line + Environment.NewLine, Encoding.UTF8);
                MessageBox.Show("Registro agregado al reporte mensual (.txt).", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnSecShow_Click(object sender, EventArgs e)
        {
            try
            {
                lstSecOutput.Items.Clear();
                if (!File.Exists(SECUENCIAL_TXT))
                {
                    MessageBox.Show("No existe el archivo de reporte.");
                    return;
                }
                var lines = File.ReadAllLines(SECUENCIAL_TXT, Encoding.UTF8);
                foreach (var ln in lines)
                {
                    if (string.IsNullOrWhiteSpace(ln)) continue;
                    var parts = SplitCsv(ln);
                    lstSecOutput.Items.Add($"Matrícula: {parts[0]}, Nombre: {parts[1]}, Carrera: {parts[2]}, Calificación: {parts[3]}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // ------------------ Indexado (estudiantes.dat + indice.idx) ------------------
        private void btnIdxInsert_Click(object sender, EventArgs e)
        {
            try
            {
                var mat = int.Parse(txtIdxMat.Text.Trim());
                var nombre = txtIdxNombre.Text.Trim();
                var carrera = txtIdxCarrera.Text.Trim();
                var grade = float.Parse(txtIdxCalif.Text.Trim());

                int position;
                using (var fs = new FileStream(INDEXED_DATA, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None))
                {
                    position = (int)(fs.Length / STUDENT_RECORD_SIZE);
                    fs.Seek(fs.Length, SeekOrigin.Begin);
                    using (var bw = new BinaryWriter(fs, Encoding.UTF8, leaveOpen: true))
                    {
                        bw.Write(mat);
                        WriteFixedString(bw, nombre, NAME_BYTES);
                        WriteFixedString(bw, carrera, CAREER_BYTES);
                        bw.Write(grade);
                        bw.Write((byte)1);
                    }
                }
                using (var fs = new FileStream(INDEX_FILE, FileMode.Append, FileAccess.Write))
                using (var bw = new BinaryWriter(fs))
                {
                    bw.Write(mat);
                    bw.Write(position);
                }
                MessageBox.Show($"Estudiante insertado en posición {position} y agregado al índice.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnIdxSearch_Click(object sender, EventArgs e)
        {
            try
            {
                lstIdxOutput.Items.Clear();
                if (!File.Exists(INDEX_FILE) || !File.Exists(INDEXED_DATA))
                {
                    MessageBox.Show("Faltan archivos de datos o índice.");
                    return;
                }
                var mat = int.Parse(txtIdxSearchMat.Text.Trim());
                int? position = null;
                using (var fs = new FileStream(INDEX_FILE, FileMode.Open, FileAccess.Read))
                using (var br = new BinaryReader(fs))
                {
                    while (fs.Position + INDEX_RECORD_SIZE <= fs.Length)
                    {
                        var m = br.ReadInt32();
                        var pos = br.ReadInt32();
                        if (m == mat)
                        {
                            position = pos;
                            break;
                        }
                    }
                }
                if (!position.HasValue)
                {
                    MessageBox.Show("Matrícula no encontrada en el índice.");
                    return;
                }
                using (var fs = new FileStream(INDEXED_DATA, FileMode.Open, FileAccess.Read))
                using (var br = new BinaryReader(fs, Encoding.UTF8))
                {
                    long offset = (long)position.Value * STUDENT_RECORD_SIZE;
                    fs.Seek(offset, SeekOrigin.Begin);
                    var m = br.ReadInt32();
                    var nombre = ReadFixedString(br, NAME_BYTES);
                    var carrera = ReadFixedString(br, CAREER_BYTES);
                    var grade = br.ReadSingle();
                    var active = br.ReadByte();
                    if (active == 0)
                    {
                        MessageBox.Show("Registro marcado como inactivo.");
                        return;
                    }
                    lstIdxOutput.Items.Add($"Encontrado - Matrícula: {m}, Nombre: {nombre}, Carrera: {carrera}, Calificación: {grade}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnIdxShowAll_Click(object sender, EventArgs e)
        {
            try
            {
                lstIdxOutput.Items.Clear();
                if (!File.Exists(INDEXED_DATA))
                {
                    MessageBox.Show("No existe el archivo de datos.");
                    return;
                }
                using (var fs = new FileStream(INDEXED_DATA, FileMode.Open, FileAccess.Read))
                using (var br = new BinaryReader(fs, Encoding.UTF8))
                {
                    int pos = 0;
                    while (fs.Position + STUDENT_RECORD_SIZE <= fs.Length)
                    {
                        var m = br.ReadInt32();
                        var nombre = ReadFixedString(br, NAME_BYTES);
                        var carrera = ReadFixedString(br, CAREER_BYTES);
                        var grade = br.ReadSingle();
                        var active = br.ReadByte();
                        if (active == 1)
                        {
                            lstIdxOutput.Items.Add($"Pos {pos} - Matrícula: {m}, Nombre: {nombre}, Carrera: {carrera}, Calificación: {grade}");
                        }
                        pos++;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // ------------------ Directo (Hash) pagos ------------------
        private void EnsurePaymentsFileInitialized()
        {
            if (File.Exists(PAYMENTS_FILE)) return;
            using (var fs = new FileStream(PAYMENTS_FILE, FileMode.CreateNew, FileAccess.Write))
            using (var bw = new BinaryWriter(fs))
            {
                for (int i = 0; i < HASH_SLOTS; i++)
                {
                    bw.Write(0);
                    bw.Write(0.0d);
                    bw.Write((byte)0);
                }
            }
        }

        private void btnHashInsert_Click(object sender, EventArgs e)
        {
            try
            {
                var mat = int.Parse(txtHashMat.Text.Trim());
                var monto = double.Parse(txtHashMonto.Text.Trim());
                int pos = mat % HASH_SLOTS;
                bool inserted = false;
                using (var fs = new FileStream(PAYMENTS_FILE, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
                using (var br = new BinaryReader(fs, Encoding.UTF8, leaveOpen: true))
                using (var bw = new BinaryWriter(fs, Encoding.UTF8, leaveOpen: true))
                {
                    for (int i = 0; i < HASH_SLOTS; i++)
                    {
                        long offset = (long)pos * PAYMENT_SLOT_SIZE;
                        fs.Seek(offset, SeekOrigin.Begin);
                        var existingMat = br.ReadInt32();
                        var existingAmount = br.ReadDouble();
                        var active = br.ReadByte();
                        if (active == 0 || existingMat == mat)
                        {
                            fs.Seek(offset, SeekOrigin.Begin);
                            bw.Write(mat);
                            bw.Write(monto);
                            bw.Write((byte)1);
                            inserted = true;
                            MessageBox.Show($"Pago registrado en posición {pos} (hash).");
                            break;
                        }
                        pos = (pos + 1) % HASH_SLOTS;
                    }
                }
                if (!inserted) MessageBox.Show("Mapa de hash lleno, no se pudo insertar el pago.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnHashConsult_Click(object sender, EventArgs e)
        {
            try
            {
                lstHashOutput.Items.Clear();
                var mat = int.Parse(txtHashSearchMat.Text.Trim());
                int pos = mat % HASH_SLOTS;
                bool found = false;
                using (var fs = new FileStream(PAYMENTS_FILE, FileMode.Open, FileAccess.Read))
                using (var br = new BinaryReader(fs))
                {
                    for (int i = 0; i < HASH_SLOTS; i++)
                    {
                        long offset = (long)pos * PAYMENT_SLOT_SIZE;
                        fs.Seek(offset, SeekOrigin.Begin);
                        var existingMat = br.ReadInt32();
                        var existingAmount = br.ReadDouble();
                        var active = br.ReadByte();
                        if (active == 0) break;
                        if (existingMat == mat && active == 1)
                        {
                            lstHashOutput.Items.Add($"Pago encontrado en posición {pos}: Matrícula {existingMat}, Monto {existingAmount}");
                            found = true;
                            break;
                        }
                        pos = (pos + 1) % HASH_SLOTS;
                    }
                }
                if (!found) MessageBox.Show("Pago no encontrado para esa matrícula.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // ------------------ Utilidades ------------------
        static string EscapeCsv(string s) => s?.Replace("\"", "\"\"") ?? "";
        static string[] SplitCsv(string line)
        {
            var parts = line.Split(',');
            if (parts.Length >= 4)
            {
                var mat = parts[0];
                var nota = parts[^1];
                var carrera = parts[^2];
                var nombreParts = new string[parts.Length - 3];
                Array.Copy(parts, 1, nombreParts, 0, parts.Length - 3);
                var nombre = string.Join(",", nombreParts);
                return new[] { mat, nombre, carrera, nota };
            }
            return new[] { "", "", "", "" };
        }

        static void WriteFixedString(BinaryWriter bw, string s, int maxBytes)
        {
            var bytes = Encoding.UTF8.GetBytes(s ?? "");
            if (bytes.Length > maxBytes)
            {
                bw.Write(bytes, 0, maxBytes);
            }
            else
            {
                bw.Write(bytes);
                bw.Write(new byte[maxBytes - bytes.Length]);
            }
        }

        static string ReadFixedString(BinaryReader br, int maxBytes)
        {
            var bytes = br.ReadBytes(maxBytes);
            var str = Encoding.UTF8.GetString(bytes);
            var idx = str.IndexOf('\0');
            if (idx >= 0) str = str.Substring(0, idx);
            return str.Trim();
        }
    }
}

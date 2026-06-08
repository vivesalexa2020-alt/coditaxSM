import sqlite3
conn = sqlite3.connect(r'C:\Users\alexandra\AppData\Roaming\pgAdmin\pgadmin4.db')
c = conn.cursor()
c.execute("SELECT id, name, host, port, maintenance_db, username FROM server ORDER BY id")
rows = c.fetchall()
for row in rows:
    print(f'Antes -> ID:{row[0]} | Name:{row[1]} | DB:{row[4]}')

c.execute("UPDATE server SET maintenance_db = 'taxiSMG' WHERE id = 1")
conn.commit()

c.execute("SELECT id, name, host, port, maintenance_db, username FROM server ORDER BY id")
rows = c.fetchall()
for row in rows:
    print(f'Despues -> ID:{row[0]} | Name:{row[1]} | DB:{row[4]}')
conn.close()

from sqlalchemy.orm import DeclarativeBase
from sqlalchemy import Integer, String, Column


class Base(DeclarativeBase):
    pass

class Usuario(Base):
    __tablename__ = "Usuario"

    id = Column('id', Integer, primary_key=True, autoincrement=True)
    nome = Column('nome', String(255), nullable=False)
    email = Column('email', String(255), nullable=False, unique=True)
    senha = Column('senha', String(255),nullable=False)

    def __init__(self, nome, email, senha):
        nome = self.nome
        email = self.email
        senha = self.senha

    def crip_senha(self, senha):    
        self.senha = sha256.
        
    def verificar_senha(self, senha):
        return 

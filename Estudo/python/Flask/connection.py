import os
import dotenv
from flask_sqlalchemy import SQLAlchemy
from sqlalchemy.orm import DeclarativeBase


dotenv.load_dotenv()

db = SQLAlchemy()

class Base(DeclarativeBase):
    pass

class Config():
    SQLALCHEMY_DATABASE_URI = os.getenv("URL_BANCO")
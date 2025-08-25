-- Student Master
CREATE INDEX index_academicyear ON studentmaster (academicyear);
CREATE INDEX index_shiftname ON studentmaster (shiftname);
CREATE INDEX index_std ON studentmaster (std);
CREATE INDEX index_div ON studentmaster (div);
CREATE INDEX index_fullname ON studentmaster (academicyear);
CREATE INDEX index_cardid ON studentmaster (cardid);
CREATE INDEX index_fname ON studentmaster (fname);
CREATE INDEX index_mname ON studentmaster (mname);
CREATE INDEX index_lname ON studentmaster (lname);

-- ID Card Data
CREATE INDEX index_idcarddata_academicyear ON idcarddata (academicyear);
CREATE INDEX index_idcarddata_shiftname ON idcarddata (shiftname);
CREATE INDEX index_idcarddata_std ON idcarddata (std);
CREATE INDEX index_idcarddata_div ON idcarddata (div);
CREATE INDEX index_idcarddata_fullname ON idcarddata (academicyear);
CREATE INDEX index_idcarddata_cardid ON idcarddata (cardid);
CREATE INDEX index_idcarddata_fname ON idcarddata (fname);
CREATE INDEX index_idcarddata_mname ON idcarddata (mname);
CREATE INDEX index_idcarddata_lname ON idcarddata (lname);


